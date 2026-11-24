# Mille.Ecommerce - Frontend

A **Vue 3 + TypeScript** web app for the Mille.Ecommerce backend. It contains two experiences in one codebase: a **customer storefront** (browse, cart, checkout, orders, profile) and an **admin dashboard** (categories, products, orders, coupons).

Part of the [Mille.Ecommerce monorepo](../../README.md). The API it talks to is documented in the [Backend README](../backend/README.md).

> **Status:** in development. Core shopping and admin flows work end to end with COD payment; online payment gateways and role-based route guards are still planned.

## Table of Contents

- [Tech Stack](#tech-stack)
- [Screens and Routes](#screens-and-routes)
- [Project Structure](#project-structure)
- [Key Implementation Details](#key-implementation-details)
- [Getting Started](#getting-started)
- [Scripts](#scripts)
- [Roadmap](#roadmap)

## Tech Stack

| Concern | Technology |
| --- | --- |
| Framework | Vue 3 (Composition API) + TypeScript |
| Build tool | Vite |
| State management | Pinia |
| Routing | Vue Router |
| UI components | shadcn-vue (built on [reka-ui](https://reka-ui.com)) |
| Styling | Tailwind CSS 4 |
| Forms & validation | TanStack Form + Zod |
| HTTP client | Axios, with interceptors for JWT injection and token refresh |

## Screens and Routes

The app uses three layouts, selected through route `meta.layout`: `auth`, `storefront`, and `admin`.

**Storefront**

| Route | Screen | Login required |
| --- | --- | --- |
| `/` | Home | No |
| `/products` | Product list with category filter, keyword search, pagination | No |
| `/products/:id` | Product detail with variants, images, and reviews | No |
| `/cart` | Cart (update quantity, remove items) | No (API calls need a session) |
| `/checkout` | Shipping info, payment method, coupon code | Yes |
| `/orders` | My orders: detail, cancel, review products from completed orders | Yes |
| `/profile` | Profile, avatar upload, shipping address management | Yes |

**Auth**

| Route | Screen |
| --- | --- |
| `/login` | Log in |
| `/register` | Register |

**Admin**

| Route | Screen |
| --- | --- |
| `/admin/products` | Product list: create, edit (variants and images), delete, detail |
| `/admin/categories` | Category list: create, edit, delete |
| `/admin/orders` | Order list: detail, update status, confirm payment |
| `/admin/coupons` | Coupon list: create, edit, delete |

## Project Structure

```
src/frontend/mille-ecommerce/src/
├── modules/                  # Feature modules, each owns its slice of the app
│   ├── auth/                 # Login, register, change password, logout
│   ├── users/                # Profile, addresses, avatar
│   ├── categories/           # Category CRUD
│   ├── products/             # Product list, detail, CRUD dialogs
│   ├── carts/                # Cart store, cart view
│   ├── orders/               # Checkout, my orders, admin order management
│   ├── reviews/              # Product reviews, rating stars, create-review dialog
│   └── coupons/              # Coupon CRUD, coupon validation
│       └── (each module) views/ · components/ · composables/ · services/ · stores/ · types/
├── shared/
│   ├── layouts/              # AuthLayout, StorefrontLayout, AdminLayout
│   ├── components/           # Home, NavLinks
│   ├── services/axios.ts     # Configured Axios instance
│   └── constants/ · types/ · utils/
├── components/ui/            # shadcn-vue components
├── router/                   # Route definitions and navigation guard
└── lib/                      # Shared helpers (cn)
```

Every feature module follows the same shape: `views` (pages), `components` (dialogs and widgets), `composables` (data fetching and mutation hooks such as `useCreateProduct`), `services` (API calls), and `types`.

## Key Implementation Details

- **Auth and session**: the Pinia `authStore` keeps the access token, refresh token, and user info, persisted in `localStorage` and restored by the router guard on navigation. Routes with `meta.requiresAuth` redirect to `/login` when there is no session.
- **Automatic token refresh**: the shared Axios instance attaches the access token to every request. On a `401` it calls the refresh-token endpoint, retries the original request once, and logs the user out if the refresh fails.
- **Cart**: the cart store keeps a local snapshot of the server cart and refreshes it after every add, update, or remove.
- **Checkout**: validates a coupon code against the cart before placing the order and shows the discount.
- **Forms**: built with TanStack Form and validated with Zod schemas.
- **Server error display**: composables read the backend's `message` and field-level `errors` and show them in the UI.
- **UI**: shadcn-vue components styled with Tailwind CSS, with skeleton loading states for product cards.

## Getting Started

### Prerequisites

- Node.js `^22.18.0` or `>=24.12.0`
- The [backend API](../backend/README.md) running locally

### Setup

```bash
cd src/frontend/mille-ecommerce
npm install
```

Create a `.env` file pointing to the backend API:

```
VITE_BASE_API_URL=https://localhost:7196/api
```

Start the dev server:

```bash
npm run dev
```

The app runs at `http://localhost:5173`. This is the origin allowed by the backend's CORS policy, so keep that port or update the policy in the backend's `Program.cs`.

To use the admin dashboard, log in with the seeded admin account (`admin@mille.com` / `Admin@123`, development only) and open `/admin/products`, or use the "Admin Page" link in the account menu.

## Roadmap

- [x] Auth (login, register, auto token refresh)
- [x] Admin: categories, products, orders, coupons
- [x] Storefront: products, product detail, cart, checkout, my orders, profile
- [x] Reviews and coupons in the shopping flow
- [ ] Role-based route guards for `/admin` pages
- [ ] VNPay / Stripe payment flow
- [ ] Unit/component tests
- [ ] Dockerfile and deployment
