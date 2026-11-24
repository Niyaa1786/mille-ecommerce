# Mille.Ecommerce - Backend API

REST API for an e-commerce system, built with **ASP.NET Core (.NET 10)** and **Clean Architecture**. It covers authentication, catalog (categories, products, variants, images), cart, orders with status history, COD payment, product reviews, and coupons.

Part of the [Mille.Ecommerce monorepo](../../README.md). The frontend that consumes this API is documented in the [Frontend README](../frontend/README.md).

## Table of Contents

- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Business Rules](#business-rules)
- [Authorization](#authorization)
- [API Reference](#api-reference)
- [Getting Started](#getting-started)
- [Running with Docker](#running-with-docker)
- [Default Admin Account](#default-admin-account)
- [Response Format](#response-format)
- [Roadmap](#roadmap)

## Tech Stack

| Concern | Technology |
| --- | --- |
| Framework | ASP.NET Core Web API, .NET 10 |
| ORM / Database | Entity Framework Core 10, SQL Server |
| Architecture | Clean Architecture, feature-based use cases, no MediatR |
| Authentication | JWT Bearer (access token + refresh token) |
| Password hashing | BCrypt.Net-Next |
| Validation | FluentValidation |
| Logging | Serilog (console) |
| File storage | Cloudinary (product images, avatars) |
| API docs | OpenAPI + Scalar |
| DI helper | Scrutor (auto-registers every class ending with `UseCase`) |
| Containerization | Docker, multi-stage build |

## Architecture

```
src/backend/Mille/
├── Mille.Api/              # Controllers, GlobalExceptionHandler, ApiResponse, Program.cs
├── Mille.Application/      # Use cases, requests/responses, validators, interfaces
│   └── Features/           # Auth, Users, Categories, Products, Carts, Orders, Reviews, Coupons
├── Mille.Domain/           # Entities, enums, domain exceptions, repository interfaces
└── Mille.Infrastructure/   # AppDbContext, migrations, repositories, Unit of Work,
                            # JWT and BCrypt services, Cloudinary service
```

Dependency flow: `Api → Application → Domain` and `Infrastructure → Application → Domain`.

Each feature is one folder per operation, containing its request, response, use case, and (when needed) validator:

```
Features/Orders/CreateOrder/
├── CreateOrderRequest.cs
├── CreateOrderResponse.cs
├── CreateOrderUseCase.cs
└── CreateOrderValidator.cs
```

Highlights:

- **Rich domain model**: entities protect their own invariants through behavior methods (`Order.Confirm/Ship/Complete/Cancel`, `ProductVariant.DeductStock/Restock`, `Coupon.CalculateDiscount/Use/Release`, ...) and use private setters.
- **Repository + Unit of Work** to keep data access out of the use cases.
- **Optimistic concurrency** on coupons via `RowVersion`, so the usage limit holds under concurrent orders.
- **Centralized error handling**: a global exception handler maps validation, not-found, and domain errors to consistent responses.
- **Snapshot order items**: an order item stores the product name, SKU, and unit price at purchase time.

## Business Rules

**Orders**

- Status flow: `Pending → Confirmed → Shipping → Completed`. Each transition is saved in an order status history.
- A customer can cancel only while the order is `Pending`. An admin can cancel any order that is not already completed or cancelled.
- Creating an order checks that the cart is not empty, each product is active and not deleted, and stock is sufficient. It deducts variant stock, applies the coupon if any, creates the payment record, and clears the cart.
- Cancelling an order restocks the variants, releases the coupon (and removes its usage record), and marks the payment as failed (if pending) or refunded (if already paid).
- Completing a COD order automatically completes its pending payment.

**Payment**

- A payment record is created together with the order, with status `Pending`.
- COD is fully supported; an admin can confirm collected payment via `confirm-payment`. The `VNPay` and `Stripe` methods exist in the model, but the gateway integration is not implemented yet.

**Coupons**

- Two types: `Percentage` (max 100%) and `Fixed`.
- Optional minimum order amount, maximum discount amount, usage quantity, and start/end dates.
- A coupon is rejected when it is inactive, not yet valid, expired, out of usage, or the order is below the minimum amount. Each user can use a coupon only once.
- A coupon already used by orders cannot be deleted; deactivate it instead.

**Reviews**

- A customer can review an order item (rating 1 to 5) only from a `Completed` order they own, and only once per order item.
- The review list per product is paginated and includes the average rating.

**Catalog**

- Products have variants (SKU, size, color, price, stock) and multiple images uploaded to Cloudinary, with a thumbnail.
- Categories and products use soft delete. The product list supports filtering by category, keyword, and status, plus pagination.
- Product status: `Active`, `OutOfStock`, `Contact`, `Discontinued`. Only `Active` products can be purchased.

**Auth**

- Access token expires after 15 minutes and refresh token after 7 days by default (configurable). Each refresh issues a new token pair, and logout revokes the refresh token.

## Authorization

| Role | Permissions |
| --- | --- |
| Anonymous | Browse categories and products, read product reviews, register, log in, refresh token |
| `Customer` | Everything above, plus profile, addresses, cart, own orders, coupon validation, create reviews |
| `Admin` | Everything above, plus manage categories, products, coupons, view all orders, update order status, confirm payment |

New registrations are `Customer`. The `Admin` account comes from the seed migration.

## API Reference

All routes are prefixed with `/api`. Protected endpoints need the header `Authorization: Bearer <access_token>`.

### Auth - `/api/auth`

| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| POST | `/register` | Anonymous | Register a customer account |
| POST | `/login` | Anonymous | Log in, returns access + refresh token |
| POST | `/refresh-token` | Anonymous | Issue a new token pair |
| POST | `/logout` | Authenticated | Revoke the refresh token |
| POST | `/change-password` | Authenticated | Change password |

### Users - `/api/users`

| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| GET | `/profile` | Authenticated | Get profile |
| PUT | `/profile` | Authenticated | Update profile |
| POST | `/avatar` | Authenticated | Upload avatar |
| POST | `/addresses` | Authenticated | Add shipping address |
| PUT | `/addresses/{addressId}` | Authenticated | Update address |
| DELETE | `/addresses/{addressId}` | Authenticated | Delete address |

### Categories - `/api/categories`

| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| GET | `/` , `/{id}` | Anonymous | List / get category |
| POST | `/` | Admin | Create |
| PUT | `/{id}` | Admin | Update |
| DELETE | `/{id}` | Admin | Soft delete |

### Products - `/api/products`

| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| GET | `/` | Anonymous | List (filter: `categoryId`, `keyword`, `status`, `includeDeleted`; paginated) |
| GET | `/{id}` | Anonymous | Product detail with variants and images |
| POST | `/` | Admin | Create product (multipart form: variants + images) |
| PUT | `/{id}` | Admin | Update product |
| PUT | `/{id}/images` | Admin | Update product images (multipart form) |
| DELETE | `/{id}` | Admin | Soft delete |

### Cart - `/api/carts` (Authenticated)

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/` | Get current cart |
| POST | `/items` | Add item |
| PUT | `/items/{cartItemId}` | Update quantity |
| DELETE | `/items/{cartItemId}` | Remove item |

### Orders - `/api/orders`

| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| POST | `/` | Authenticated | Create order from cart (optional `couponCode`, `paymentMethod`) |
| GET | `/my-orders` | Authenticated | Orders of the current user |
| GET | `/{id}` | Authenticated | Order detail with items and status history |
| POST | `/{id}/cancel` | Authenticated | Cancel own order (only while `Pending`) |
| GET | `/` | Admin | List all orders (filter: `status`, `keyword`; paginated) |
| PUT | `/{id}/status` | Admin | Update order status |
| POST | `/{id}/confirm-payment` | Admin | Confirm COD payment |

### Reviews - `/api/reviews`

| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| POST | `/` | Authenticated | Review an order item from a completed order |
| GET | `/product/{productId}` | Anonymous | Paginated reviews with average rating |

### Coupons - `/api/coupons`

| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| POST | `/validate` | Authenticated | Check a code against the current cart |
| GET | `/` , `/{id}` | Admin | List / get coupon |
| POST | `/` | Admin | Create coupon |
| PUT | `/{id}` | Admin | Update coupon |
| DELETE | `/{id}` | Admin | Delete (only if never used) |

## Getting Started

### Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Docker, or a full installation)
- A [Cloudinary](https://cloudinary.com) account (for image upload)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Setup

**1. Clone the repository**

```bash
git clone https://github.com/Niyaa1786/mille-ecommerce.git
cd mille-ecommerce/src/backend/Mille
```

**2. Configure.** Use [`Mille.Api/appsettings.template.json`](Mille/Mille.Api/appsettings.template.json) as a reference and put your values into `Mille.Api/appsettings.Development.json` (or User Secrets):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=MilleDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "JwtSettings": {
    "SecretKey": "<a-secret-of-at-least-32-characters>",
    "Issuer": "<issuer>",
    "Audience": "<audience>",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
  },
  "CloudinarySettings": {
    "CloudName": "<cloud-name>",
    "ApiKey": "<api-key>",
    "ApiSecret": "<api-secret>"
  }
}
```

> Never commit real secrets. Use User Secrets or environment variables, for example:
> `dotnet user-secrets set "JwtSettings:SecretKey" "<secret>" --project Mille.Api`

**3. Create the database**

```bash
dotnet ef database update --project Mille.Infrastructure --startup-project Mille.Api
```

**4. Run**

```bash
dotnet run --project Mille.Api
```

The API listens on `https://localhost:7196` and `http://localhost:5279`. In the Development environment, open the Scalar UI at `/scalar` to browse and try the endpoints.

CORS is configured for the frontend dev server at `http://localhost:5173`. Update the `Mille-FE` policy in `Program.cs` if your frontend runs elsewhere.

## Running with Docker

The multi-stage [`Dockerfile`](Mille/Dockerfile) builds with the .NET SDK image and runs on the lighter ASP.NET runtime image. It restores NuGet packages in a separate layer first to reuse the cache, and `.dockerignore` excludes `bin/`, `obj/`, and `.vs/`.

```bash
cd src/backend/Mille
docker build -t mille-api .

docker run -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection="<connection-string>" \
  -e JwtSettings__SecretKey="<secret>" \
  -e JwtSettings__Issuer="<issuer>" \
  -e JwtSettings__Audience="<audience>" \
  -e CloudinarySettings__CloudName="<cloud-name>" \
  -e CloudinarySettings__ApiKey="<api-key>" \
  -e CloudinarySettings__ApiSecret="<api-secret>" \
  mille-api
```

Notes:

- Migrations are **not** applied automatically on startup; run `dotnet ef database update` against your database first.
- Scalar is only enabled when `ASPNETCORE_ENVIRONMENT=Development`.
- If SQL Server runs on your host machine, use `host.docker.internal` as the server name inside the connection string.

## Default Admin Account

The seed migration creates one admin account:

| Field | Value |
|---|---|
| Email | `admin@mille.com` |
| Password | `Admin@123` |

> For local development and demos only. Change the password before deploying anywhere public.

## Response Format

Every response uses the same structure:

```json
{
  "isSuccess": true,
  "message": "Request Successfully",
  "data": { },
  "errors": null,
  "timeStamp": "2026-11-24T10:00:00Z"
}
```

On failure, `isSuccess` is `false`, `data` is `null`, and `errors` holds the details. Validation errors are grouped by field name:

```json
{
  "isSuccess": false,
  "message": "Validation failed.",
  "data": null,
  "errors": { "email": ["Email is required."] },
  "timeStamp": "2026-11-24T10:00:00Z"
}
```

## Roadmap

- [x] Auth, user profile, addresses, avatar
- [x] Category, product, variant, image
- [x] Cart
- [x] Order with status history
- [x] Payment (COD)
- [x] Reviews
- [x] Coupons
- [x] Dockerfile
- [ ] VNPay / Stripe integration
- [ ] Unit tests and CI
- [ ] docker-compose (API + SQL Server)
- [ ] Redis caching
