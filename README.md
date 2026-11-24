# Mille.Ecommerce

A full-stack e-commerce system built as a solo learning project: a **.NET 10 Web API** (Clean Architecture) and a **Vue 3 + TypeScript** frontend with both a customer storefront and an admin dashboard.

> **Status:** actively in development. The backend covers auth, catalog, cart, orders, COD payment, reviews, coupons, and Docker support. The frontend already has the admin dashboard and a working storefront (browse, cart, checkout, orders, profile); online payment gateways and polish are still planned.

## Table of Contents

- [Overview](#overview)
- [Project Structure](#project-structure)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Features](#features)
- [Quick Start](#quick-start)
- [Default Admin Account](#default-admin-account)
- [Roadmap](#roadmap)
- [Author](#author)

## Overview

Mille.Ecommerce is a personal project for practicing how to design and build a realistic e-commerce system: an enterprise-style backend with rich domain rules, and a frontend that consumes it for both shoppers and store admins.

| Part | Location | Details |
| --- | --- | --- |
| Backend API | [`src/backend/Mille`](src/backend/Mille) | [Backend README](src/backend/README.md) |
| Frontend (storefront + admin) | [`src/frontend/mille-ecommerce`](src/frontend/mille-ecommerce) | [Frontend README](src/frontend/README.md) |

This page gives the big picture. Configuration, API reference, and implementation details live in each part's own README.

## Project Structure

```
mille-ecommerce/
├── README.md                     # this file
└── src/
    ├── backend/
    │   ├── README.md             # backend documentation
    │   └── Mille/                # ASP.NET Core solution (Clean Architecture) + Dockerfile
    └── frontend/
        ├── README.md             # frontend documentation
        └── mille-ecommerce/      # Vue 3 + TypeScript app
```

## Tech Stack

**Backend**

| Concern | Technology |
| --- | --- |
| Language / Framework | C#, ASP.NET Core (.NET 10) |
| ORM / Database | Entity Framework Core 10, SQL Server |
| Architecture | Clean Architecture (Domain / Application / Infrastructure / Api), no MediatR |
| Authentication | JWT (access + refresh token), BCrypt password hashing |
| Validation | FluentValidation |
| Logging | Serilog |
| File storage | Cloudinary (product images, avatars) |
| API docs | OpenAPI + Scalar |
| DI helper | Scrutor |
| Containerization | Docker (multi-stage build) |

**Frontend**

| Concern | Technology |
| --- | --- |
| Framework | Vue 3 (Composition API) + TypeScript, built with Vite |
| State management | Pinia |
| Routing | Vue Router |
| UI | shadcn-vue (reka-ui) + Tailwind CSS 4 |
| Forms & validation | TanStack Form + Zod |
| HTTP client | Axios (JWT injection + automatic token refresh) |

## Architecture

The backend is split into four projects following **Clean Architecture**:

```
Mille.Domain          → Entities, enums, business rules (no dependencies)
Mille.Application     → Feature-based use cases (Auth, Users, Categories, Products,
                        Carts, Orders, Reviews, Coupons), DTOs, validators, interfaces
Mille.Infrastructure  → EF Core, repositories, Unit of Work, JWT/BCrypt, Cloudinary
Mille.Api             → Controllers, exception handling, DI, request/response handling
```

Business rules live inside the domain entities rather than in services. For example, an `Order` only allows valid status transitions (`Pending → Confirmed → Shipping → Completed`, or `Cancelled`), records every transition in a status history, and cancelling an order restocks the items, releases the coupon, and updates the payment.

The frontend is organized by feature module (`auth`, `categories`, `products`, `carts`, `orders`, `reviews`, `coupons`, `users`), each with its own `views`, `components`, `services`, `composables`, and `types`, and uses three layouts: auth, storefront, and admin.

## Features

**Customer**

- Register, log in, log out, change password (JWT access + refresh token)
- Browse and search products, view product details with variants, images, and reviews
- Cart: add, update quantity, remove items
- Checkout with shipping details, payment method, and coupon code
- View and cancel own orders; review products from completed orders
- Profile: update info, manage shipping addresses, upload avatar

**Admin**

- Manage categories, products (variants and multiple images), and coupons
- View all orders, update order status with history, confirm COD payments

**Payment**

- Cash on Delivery (COD) is fully implemented
- VNPay and Stripe: payment methods exist in the model and checkout UI, gateway integration is planned

## Quick Start

**Prerequisites:** .NET SDK 10, Node.js (`^22.18.0` or `>=24.12.0`), SQL Server, a Cloudinary account, and the EF Core CLI (`dotnet tool install --global dotnet-ef`).

**1. Backend**

```bash
cd src/backend/Mille
# Create Mille.Api/appsettings.Development.json from appsettings.template.json
# (connection string, JWT settings, Cloudinary credentials)

dotnet ef database update --project Mille.Infrastructure --startup-project Mille.Api
dotnet run --project Mille.Api
```

The API runs at `https://localhost:7196` (or `http://localhost:5279`). In the Development environment, the API reference is available through Scalar at `/scalar`.

**2. Frontend**

```bash
cd src/frontend/mille-ecommerce
npm install
# Create a .env file:  VITE_BASE_API_URL=https://localhost:7196/api
npm run dev
```

The app runs at `http://localhost:5173`, which is the origin the backend's CORS policy allows.

See the [Backend README](src/backend/README.md) and [Frontend README](src/frontend/README.md) for full details.

## Default Admin Account

The initial migration seeds one admin account:

| Field | Value |
| --- | --- |
| Email | `admin@mille.com` |
| Password | `Admin@123` |
| Role | `Admin` |

> For local development and demos only. Change the password (or deactivate the account) before deploying anywhere public.

## Roadmap

- [x] Auth, user profile, address, and avatar
- [x] Category, product, variant, and image management
- [x] Cart and order with status history
- [x] Payment (COD)
- [x] Product reviews and coupons
- [x] Docker support for the API
- [x] Admin dashboard and customer storefront (core flows)
- [ ] VNPay / Stripe integration
- [ ] Role-based route guards for admin pages in the frontend
- [ ] Unit tests and CI (GitHub Actions)
- [ ] docker-compose for the whole stack
- [ ] Redis caching

## Author

**Trần Minh Thành**: [GitHub](https://github.com/Niyaa1786) · [LinkedIn](https://www.linkedin.com/in/tr%E1%BA%A7n-minh-th%C3%A0nh-b56a40385/)
