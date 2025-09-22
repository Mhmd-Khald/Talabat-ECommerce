# Talabat E-Commerce Backend (ASP.NET Core 6)

---

## 📌 Overview
This project is a **Talabat-style food delivery and e-commerce backend**, built with **ASP.NET Core 6 Web API**.  
It provides complete backend services for authentication, catalog management, shopping basket, and identity management.  
The solution follows **Clean Architecture**, **Repository & Specification Patterns**, and leverages **EF Core + Redis** for performance.  

---

## 🚀 Features
- 🔐 **Authentication & Authorization**
  - ASP.NET Identity with `AppUser` + `Address`
  - JWT Bearer authentication with roles and claims
  - Account management: Login, Register, Profile, Address

- 🛒 **Shopping Basket (Redis)**
  - Store/retrieve baskets in Redis with expiry
  - Basket items with brand, type, quantity

- 📦 **Catalog**
  - Products, Brands, Types
  - Search, Filter, Sort, Pagination
  - AutoMapper DTOs + Picture URL resolver

- 🧩 **Specification Pattern**
  - Clean reusable queries with filtering, sorting, includes, pagination
  - Used in Product & Employee queries

- ⚡ **Infrastructure**
  - Redis caching for baskets
  - Global exception middleware with JSON responses
  - AutoMapper for DTO mapping
  - Swagger documentation

- 🌱 **Data Seeding**
  - Products, Brands, Types (from JSON)
  - Default Identity user

---

## 🛠️ Tech Stack
- **.NET 6** (ASP.NET Core Web API)
- **Entity Framework Core 6**
- **ASP.NET Identity + JWT**
- **Redis** (`StackExchange.Redis`)
- **AutoMapper**
- **Swagger / Swashbuckle**
- **SQL Server**

---

## 📦 Key APIs

### 🔑 Accounts
- `POST /api/account/login`
- `POST /api/account/register`
- `GET /api/account/getcurrentuser`
- `GET /api/account/address`
- `PUT /api/account/address`

### 🛒 Baskets
- `GET /api/bskets?id={basketId}`
- `POST /api/bskets`
- `DELETE /api/bskets?basketId={id}`

### 📦 Products
- `GET /api/products` (with filters, search, pagination)
- `GET /api/products/{id}`
- `GET /api/products/brands`
- `GET /api/products/types`
---

## 🌟 Future Enhancements
- Add **Order Management** module
- Payment gateway integration
- Docker & Kubernetes deployment
- Unit & Integration tests

---

## 🤝 Contributing
Contributions are welcome!  
Fork, make your changes, and submit a PR.
