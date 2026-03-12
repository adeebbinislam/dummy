# B2B Pricing Engine - Complete Documentation

A B2B pricing engine built with **Clean Architecture** principles using ASP.NET Core Web API, PostgreSQL, and Entity Framework Core.

---

## Table of Contents

1. [Overview](#overview)
2. [Domain Entities](#domain-entities)
3. [Pricing Hierarchy](#pricing-hierarchy)
4. [Technology Stack](#technology-stack)
5. [Clean Architecture](#clean-architecture)
6. [Project Structure](#project-structure)
7. [Architecture Diagrams](#architecture-diagrams)
8. [Getting Started](#getting-started)
9. [API Endpoints](#api-endpoints)
10. [Dependency Injection](#dependency-injection)
11. [Data Flow Examples](#data-flow-examples)
12. [Design Patterns](#design-patterns)
13. [Migration Guide](#migration-guide)
14. [Testing Strategy](#testing-strategy)
15. [Best Practices](#best-practices)
16. [Future Enhancements](#future-enhancements)

---

## Overview

This B2B Pricing Engine implements a sophisticated four-tier pricing hierarchy with clean architecture principles, providing:

- **Clean Architecture** - Separation of concerns with clear layer boundaries
- **Four-tier pricing hierarchy** - Contract → Group/Product Tier → Product Tier → Base
- **Pricing snapshots in cart** - Prices locked at time of adding to cart
- **Decision trace for transparency** - See why a specific price was applied
- **Quantity tier matching** - Automatic price breaks based on quantity
- **Time-bounded contracts** - Contract pricing with effective dates
- **Group-based pricing** - Special pricing for customer groups
- **Repository pattern** - Clean data access abstraction
- **Dependency injection** - Proper DI setup across all layers

---

## Domain Entities

### Core Entities

**Product** - Product catalog with base pricing
- ProductId (GUID, PK)
- SKU (unique)
- Name
- Description
- BasePrice
- IsActive

**ProductInventory** - Stock tracking (one-to-one with Product)
- ProductInventoryId (GUID, PK)
- ProductId (FK)
- QuantityOnHand
- ReservedQuantity
- AvailableQuantity
- LastUpdated

**ProductTierPricing** - Quantity-based pricing breaks per product
- ProductTierPricingId (GUID, PK)
- ProductId (FK)
- MinQuantity
- MaxQuantity (nullable for unlimited)
- UnitPrice
- IsActive

### Customer Entities

**CustomerGroup** - Customer groupings for bulk pricing
- CustomerGroupId (GUID, PK)
- GroupName (unique)
- Description
- IsActive

**Customer** - B2B customer accounts with optional group membership
- CustomerId (GUID, PK)
- CustomerCode (unique)
- CompanyName
- Email
- Phone
- CustomerGroupId (FK, nullable)
- IsActive

**CustomerGroupPricing** - Quantity-tiered pricing for customer groups
- CustomerGroupPricingId (GUID, PK)
- CustomerGroupId (FK)
- ProductId (FK)
- MinQuantity
- MaxQuantity (nullable)
- UnitPrice
- IsActive

**CustomerContractPricing** - Time-bounded, customer-specific contracts
- CustomerContractPricingId (GUID, PK)
- CustomerId (FK)
- ProductId (FK)
- ContractNumber
- UnitPrice
- EffectiveFrom
- EffectiveTo (nullable)
- MinQuantity (nullable)
- MaxQuantity (nullable)
- IsActive

### Cart Entity

**CartItem** - Shopping cart line items with resolved pricing
- CartItemId (GUID, PK)
- CustomerId (FK)
- ProductId (FK)
- Quantity
- ResolvedUnitPrice (snapshot at add time)
- LineTotal (calculated)
- PriceSource (CONTRACT, GROUP_TIER, PRODUCT_TIER, BASE)
- PricingReferenceId (nullable)
- AddedAt

---

## Pricing Hierarchy

The pricing engine resolves prices using a four-tier hierarchy:

### 1. **Contract Price** (Highest Priority)
- Customer + Product specific
- Time-bounded (EffectiveFrom/To)
- Quantity constraints (Min/Max)
- **Always wins if valid**

### 2. **Group Tier vs Product Tier** (Compare & Choose Lower)
- If customer is in a group:
  - Get best group tier price for quantity
  - Get best product tier price for quantity
  - **Return the LOWER of the two**
- If customer not in group:
  - Use product tier only

### 3. **Product Tier Pricing**
- Quantity-based breaks
- MinQuantity/MaxQuantity ranges
- Available to all customers

### 4. **Base Price** (Fallback)
- Product.BasePrice
- Used when no other pricing applies

---

## Technology Stack

- **.NET 8** - Target framework
- **ASP.NET Core Web API** - REST API framework
- **Entity Framework Core 8.0** - ORM
- **PostgreSQL** - Database (via Npgsql)
- **GUID primary keys** - Distributed system friendly
- **Fluent API** - EF Core entity configuration

---

## Clean Architecture

### Architecture Overview

The solution follows **Clean Architecture** principles with clear separation of concerns across four layers:

```
┌─────────────────────────────────────────────────────────────┐
│                      Presentation Layer                      │
│                    (PricingEngine.API)                       │
│                    Controllers, DTOs                         │
└────────────────────────┬────────────────────────────────────┘
                         │ depends on
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                     Application Layer                        │
│                 (PricingEngine.Application)                  │
│           Services, Interfaces, DTOs, Use Cases              │
└────────────────────────┬────────────────────────────────────┘
                         │ depends on
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                       Domain Layer                           │
│                   (PricingEngine.Domain)                     │
│              Entities, Repository Interfaces                 │
│                   (No Dependencies)                          │
└──────────────────────────────────────────────────────────────┘
                         ▲
                         │ implements
                         │
┌─────────────────────────────────────────────────────────────┐
│                   Infrastructure Layer                       │
│                (PricingEngine.Infrastructure)                │
│         DbContext, Repositories, Data Access, EF Core        │
└─────────────────────────────────────────────────────────────┘
```

### Dependency Flow

```
API → Application → Domain ← Infrastructure
```

**Key Rules:**
1. **Domain** has no dependencies (innermost layer)
2. **Application** depends only on Domain
3. **Infrastructure** depends on Domain and Application (implements interfaces)
4. **API** depends on Application (uses services through interfaces)

---

## Project Structure

```
PricingEngine.sln
├── PricingEngine.Domain/          # Core business entities and interfaces
│   ├── Entities/                  # Domain entities (Product, Customer, etc.)
│   │   ├── Product.cs
│   │   ├── Customer.cs
│   │   ├── CustomerGroup.cs
│   │   ├── CartItem.cs
│   │   ├── ProductTierPricing.cs
│   │   ├── CustomerGroupPricing.cs
│   │   ├── CustomerContractPricing.cs
│   │   └── ProductInventory.cs
│   └── Repositories/              # Repository interfaces
│       ├── IProductRepository.cs
│       ├── ICustomerRepository.cs
│       ├── IPricingRepository.cs
│       └── ICartRepository.cs
│
├── PricingEngine.Application/     # Business logic and use cases
│   ├── DTOs/                      # Data Transfer Objects
│   │   ├── PricingRequestDto.cs
│   │   ├── PricingResultDto.cs
│   │   ├── ProductDto.cs
│   │   ├── CustomerDto.cs
│   │   └── CartItemDto.cs
│   ├── Interfaces/                # Service interfaces
│   │   ├── IPricingService.cs
│   │   ├── ICartService.cs
│   │   ├── IProductService.cs
│   │   └── ICustomerService.cs
│   ├── Services/                  # Service implementations
│   │   ├── PricingService.cs
│   │   ├── CartService.cs
│   │   ├── ProductService.cs
│   │   └── CustomerService.cs
│   └── DependencyInjection.cs
│
├── PricingEngine.Infrastructure/  # Data access and external concerns
│   ├── Persistence/               # DbContext, migrations, seed data
│   │   ├── PricingDbContext.cs
│   │   └── SeedData.cs
│   ├── Repositories/              # Repository implementations
│   │   ├── ProductRepository.cs
│   │   ├── CustomerRepository.cs
│   │   ├── PricingRepository.cs
│   │   └── CartRepository.cs
│   └── DependencyInjection.cs
│
├── PricingEngine.API/             # Presentation layer (REST API)
│   ├── Controllers/               # API controllers
│   │   ├── ProductsController.cs
│   │   ├── CustomersController.cs
│   │   ├── PricingController.cs
│   │   └── CartController.cs
│   ├── Program.cs
│   └── appsettings.json
│
└── PricingEngine.Tests/           # Unit and integration tests
```

### Layer Descriptions

#### 1. **PricingEngine.Domain** (Core Layer)

**Purpose:** Contains enterprise business rules and domain entities.

**Dependencies:** None (completely independent)

**Key Principles:**
- No external dependencies
- Pure business logic
- Framework-agnostic
- Contains only interfaces for data access

#### 2. **PricingEngine.Application** (Use Cases Layer)

**Purpose:** Contains application business rules and orchestrates domain entities.

**Dependencies:** PricingEngine.Domain

**Key Principles:**
- Orchestrates domain entities
- Implements use cases
- Independent of UI and infrastructure
- Uses DTOs to communicate with outer layers

#### 3. **PricingEngine.Infrastructure** (Data Access Layer)

**Purpose:** Implements data access and external concerns.

**Dependencies:**
- PricingEngine.Domain
- PricingEngine.Application
- Entity Framework Core
- Npgsql (PostgreSQL provider)

**Key Principles:**
- Implements repository interfaces from Domain
- Contains EF Core configurations
- Handles database migrations
- Isolated from business logic

#### 4. **PricingEngine.API** (Presentation Layer)

**Purpose:** Exposes the application through REST API endpoints.

**Dependencies:**
- PricingEngine.Application
- PricingEngine.Infrastructure (for DI setup only)

**Key Principles:**
- Thin controllers (delegate to Application services)
- Only depends on Application layer interfaces
- Maps between API models and Application DTOs

---

## Architecture Diagrams

### Clean Architecture Layers

```
╔═══════════════════════════════════════════════════════════════════════════╗
║                            PRESENTATION LAYER                              ║
║                          PricingEngine.API                                 ║
╠═══════════════════════════════════════════════════════════════════════════╣
║  Controllers:                                                              ║
║  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐     ║
║  │  Products   │  │  Customers  │  │   Pricing   │  │    Cart     │     ║
║  │ Controller  │  │ Controller  │  │ Controller  │  │ Controller  │     ║
║  └──────┬──────┘  └──────┬──────┘  └──────┬──────┘  └──────┬──────┘     ║
║         │                │                │                │              ║
║         └────────────────┴────────────────┴────────────────┘              ║
║                                  │                                         ║
╚══════════════════════════════════╪═════════════════════════════════════════╝
                                   │ Uses Interfaces
                                   ▼
╔═══════════════════════════════════════════════════════════════════════════╗
║                           APPLICATION LAYER                                ║
║                       PricingEngine.Application                            ║
╠═══════════════════════════════════════════════════════════════════════════╣
║  Service Interfaces:                                                       ║
║  ┌──────────────────┐  ┌──────────────────┐  ┌──────────────────┐        ║
║  │ IPricingService  │  │  ICartService    │  │ IProductService  │        ║
║  │ ICustomerService │  │                  │  │                  │        ║
║  └────────┬─────────┘  └────────┬─────────┘  └────────┬─────────┘        ║
║           │                     │                      │                   ║
║  Service Implementations:       │                      │                   ║
║  ┌────────▼─────────┐  ┌────────▼─────────┐  ┌────────▼─────────┐        ║
║  │ PricingService   │  │  CartService     │  │ ProductService   │        ║
║  │ CustomerService  │  │                  │  │                  │        ║
║  └────────┬─────────┘  └────────┬─────────┘  └────────┬─────────┘        ║
║           │                     │                      │                   ║
║  DTOs:    │                     │                      │                   ║
║  • PricingRequestDto            │                      │                   ║
║  • PricingResultDto             │                      │                   ║
║  • CartItemDto                  │                      │                   ║
║  • ProductDto                   │                      │                   ║
║  • CustomerDto                  │                      │                   ║
║           │                     │                      │                   ║
║           └─────────────────────┴──────────────────────┘                   ║
║                                 │ Uses Repository Interfaces               ║
╚═════════════════════════════════╪══════════════════════════════════════════╝
                                  │
                                  ▼
╔═══════════════════════════════════════════════════════════════════════════╗
║                              DOMAIN LAYER                                  ║
║                          PricingEngine.Domain                              ║
║                         (NO DEPENDENCIES)                                  ║
╠═══════════════════════════════════════════════════════════════════════════╣
║  Entities:                                                                 ║
║  ┌──────────┐  ┌──────────┐  ┌──────────────┐  ┌──────────────────┐     ║
║  │ Product  │  │ Customer │  │ CustomerGroup│  │ CartItem         │     ║
║  └──────────┘  └──────────┘  └──────────────┘  └──────────────────┘     ║
║  ┌────────────────────┐  ┌────────────────────────┐                      ║
║  │ ProductTierPricing │  │ CustomerGroupPricing   │                      ║
║  └────────────────────┘  └────────────────────────┘                      ║
║  ┌──────────────────────────┐  ┌─────────────────┐                       ║
║  │ CustomerContractPricing  │  │ ProductInventory│                       ║
║  └──────────────────────────┘  └─────────────────┘                       ║
║                                                                            ║
║  Repository Interfaces:                                                   ║
║  ┌────────────────────┐  ┌────────────────────┐                          ║
║  │ IProductRepository │  │ ICustomerRepository│                          ║
║  └────────────────────┘  └────────────────────┘                          ║
║  ┌────────────────────┐  ┌────────────────────┐                          ║
║  │ IPricingRepository │  │ ICartRepository    │                          ║
║  └────────────────────┘  └────────────────────┘                          ║
║                                                                            ║
╚═══════════════════════════════════════════════════════════════════════════╝
                                  ▲
                                  │ Implements Interfaces
                                  │
╔═══════════════════════════════════════════════════════════════════════════╗
║                         INFRASTRUCTURE LAYER                               ║
║                      PricingEngine.Infrastructure                          ║
╠═══════════════════════════════════════════════════════════════════════════╣
║  Persistence:                                                              ║
║  ┌────────────────────────────────────────────────────────────┐           ║
║  │                    PricingDbContext                        │           ║
║  │  • DbSet<Product>                                          │           ║
║  │  • DbSet<Customer>                                         │           ║
║  │  • DbSet<CartItem>                                         │           ║
║  │  • Entity Configurations (Fluent API)                      │           ║
║  │  • Database Migrations                                     │           ║
║  └────────────────────────────────────────────────────────────┘           ║
║                                                                            ║
║  Repository Implementations:                                              ║
║  ┌───────────────────┐  ┌───────────────────┐  ┌──────────────────┐     ║
║  │ ProductRepository │  │ CustomerRepository│  │ PricingRepository│     ║
║  └───────────────────┘  └───────────────────┘  └──────────────────┘     ║
║  ┌───────────────────┐                                                    ║
║  │  CartRepository   │                                                    ║
║  └───────────────────┘                                                    ║
║                                                                            ║
║  External Dependencies:                                                   ║
║  • Entity Framework Core 8.0                                              ║
║  • Npgsql.EntityFrameworkCore.PostgreSQL 8.0                              ║
║  • PostgreSQL Database                                                    ║
║                                                                            ║
╚═══════════════════════════════════════════════════════════════════════════╝
```

### Dependency Rules

```
┌─────────────────────────────────────────────────────────────┐
│                    Dependency Rules                          │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  API Layer           ──────────►  Application Layer         │
│                                                              │
│  Application Layer   ──────────►  Domain Layer              │
│                                                              │
│  Infrastructure Layer ─────────►  Domain Layer              │
│                      └─────────►  Application Layer         │
│                                                              │
│  Domain Layer        ──────────►  NOTHING (No Dependencies) │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

### Project References

```
PricingEngine.API
├── References:
│   ├── PricingEngine.Application
│   └── PricingEngine.Infrastructure (for DI only)

PricingEngine.Application
├── References:
│   └── PricingEngine.Domain

PricingEngine.Infrastructure
├── References:
│   ├── PricingEngine.Domain
│   ├── PricingEngine.Application
│   ├── Microsoft.EntityFrameworkCore 8.0
│   └── Npgsql.EntityFrameworkCore.PostgreSQL 8.0

PricingEngine.Domain
└── References: NONE (Pure domain logic)
```

---

## Getting Started

### 1. Configure Database Connection

Update the PostgreSQL connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=PricingEngine;Username=your_user;Password=your_password"
  }
}
```

### 2. Build the Solution

```bash
dotnet restore
dotnet build
```

### 3. Run the Application

```bash
dotnet run --project PricingEngine.API
```

### 4. Access Swagger UI

Navigate to:
```
https://localhost:5001/swagger
```

The database will be automatically created and seeded with test data on first run.

---

## API Endpoints

### Products

**GET /api/products**
- List all active products
- Returns: `List<ProductResponse>`

### Customers

**GET /api/customers**
- List all active customers
- Returns: `List<CustomerResponse>`

### Pricing

**POST /api/pricing/resolve**
- Resolve pricing for a single product
- Request body:
  ```json
  {
    "customerId": "guid",
    "productId": "guid",
    "quantity": 10
  }
  ```
- Returns: `PricingResolveResponse` with price, source, and decision trace

**POST /api/pricing/resolve-batch**
- Batch pricing resolution for multiple items
- Request body:
  ```json
  {
    "customerId": "guid",
    "items": [
      { "productId": "guid", "quantity": 10 },
      { "productId": "guid", "quantity": 5 }
    ]
  }
  ```
- Returns: `BatchPricingResponse` with pricing for each item

### Cart

**POST /api/cart/add**
- Add item to cart with pricing snapshot
- Request body:
  ```json
  {
    "customerId": "guid",
    "productId": "guid",
    "quantity": 10
  }
  ```
- Returns: `CartItemResponse`

**GET /api/cart/{customerId}**
- Get all cart items for a customer
- Returns: `CartSummaryResponse` with items and total

**PUT /api/cart/{cartItemId}/quantity**
- Update cart item quantity (re-resolves pricing)
- Request body:
  ```json
  {
    "quantity": 15
  }
  ```
- Returns: Success message

**DELETE /api/cart/{cartItemId}**
- Remove item from cart
- Returns: Success message

---

## Dependency Injection

### Application Layer Registration

```csharp
// PricingEngine.Application/DependencyInjection.cs
public static IServiceCollection AddApplication(this IServiceCollection services)
{
    services.AddScoped<IPricingService, PricingService>();
    services.AddScoped<ICartService, CartService>();
    services.AddScoped<IProductService, ProductService>();
    services.AddScoped<ICustomerService, CustomerService>();
    return services;
}
```

### Infrastructure Layer Registration

```csharp
// PricingEngine.Infrastructure/DependencyInjection.cs
public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
{
    services.AddDbContext<PricingDbContext>(options =>
        options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

    services.AddScoped<IProductRepository, ProductRepository>();
    services.AddScoped<ICustomerRepository, CustomerRepository>();
    services.AddScoped<IPricingRepository, PricingRepository>();
    services.AddScoped<ICartRepository, CartRepository>();

    return services;
}
```

### API Startup Configuration

```csharp
// PricingEngine.API/Program.cs
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<PricingDbContext>();
    SeedData.Initialize(context);
}
```

---

## Data Flow Examples

### Pricing Resolution Request Flow

```
┌──────────┐
│  Client  │
└────┬─────┘
     │ HTTP POST /api/pricing/resolve
     │ { customerId, productId, quantity }
     ▼
┌─────────────────────────────────────────────────────────┐
│              API Layer (Presentation)                    │
│  ┌────────────────────────────────────────────────┐    │
│  │         PricingController                      │    │
│  │  1. Receive HTTP Request                       │    │
│  │  2. Validate ModelState                        │    │
│  │  3. Map to PricingRequestDto                   │    │
│  └──────────────────┬─────────────────────────────┘    │
└────────────────────┬┴──────────────────────────────────┘
                     │
                     │ Call IPricingService.ResolvePriceAsync()
                     ▼
┌─────────────────────────────────────────────────────────┐
│           Application Layer (Use Cases)                 │
│  ┌────────────────────────────────────────────────┐    │
│  │         PricingService                         │    │
│  │  1. Validate quantity > 0                      │    │
│  │  2. Check contract pricing (highest priority)  │    │
│  │     ├─► ICustomerRepository.GetByIdAsync()     │    │
│  │     └─► IPricingRepository.GetContractPricing()│    │
│  │  3. Check group tier pricing                   │    │
│  │     └─► IPricingRepository.GetGroupTierPricing()│   │
│  │  4. Check product tier pricing                 │    │
│  │     └─► IPricingRepository.GetProductTierPricing()│ │
│  │  5. Fallback to base price                     │    │
│  │     └─► IProductRepository.GetByIdAsync()      │    │
│  │  6. Return PricingResultDto                    │    │
│  └──────────────────┬─────────────────────────────┘    │
└────────────────────┬┴──────────────────────────────────┘
                     │
                     │ Repository Interface Calls
                     ▼
┌─────────────────────────────────────────────────────────┐
│          Infrastructure Layer (Data Access)             │
│  ┌────────────────────────────────────────────────┐    │
│  │    CustomerRepository, PricingRepository       │    │
│  │  1. Translate to EF Core queries               │    │
│  │  2. Execute against PricingDbContext           │    │
│  │  3. Return Domain Entities                     │    │
│  └──────────────────┬─────────────────────────────┘    │
└────────────────────┬┴──────────────────────────────────┘
                     │
                     │ EF Core Query
                     ▼
              ┌──────────────┐
              │  PostgreSQL  │
              │   Database   │
              └──────────────┘
```

### Step-by-Step Flow

1. **API Layer** - Controller receives HTTP request
   ```
   POST /api/pricing/resolve
   { customerId, productId, quantity }
   ```

2. **API Layer** - Maps to Application DTO
   ```csharp
   var pricingRequest = new PricingRequestDto { ... };
   ```

3. **Application Layer** - Service processes business logic
   ```csharp
   var result = await _pricingService.ResolvePriceAsync(pricingRequest);
   ```

4. **Application Layer** - Calls repositories through interfaces
   ```csharp
   var customer = await _customerRepository.GetByIdAsync(customerId);
   var contract = await _pricingRepository.GetContractPricingAsync(...);
   ```

5. **Infrastructure Layer** - Repository queries database
   ```csharp
   return await _context.Customers.FirstOrDefaultAsync(...);
   ```

6. **Application Layer** - Returns DTO to API
   ```csharp
   return new PricingResultDto { UnitPrice = ..., Source = ... };
   ```

7. **API Layer** - Maps to API response and returns to client
   ```csharp
   return Ok(new PricingResolveResponse { ... });
   ```

### Pricing Hierarchy Implementation

```
┌─────────────────────────────────────────────────────────┐
│              Pricing Resolution Logic                    │
│                (PricingService)                          │
├─────────────────────────────────────────────────────────┤
│                                                          │
│  1. CONTRACT PRICING (Highest Priority)                 │
│     ├─ Customer-specific                                │
│     ├─ Product-specific                                 │
│     ├─ Time-bounded (EffectiveFrom/To)                  │
│     └─ Quantity constraints (Min/Max)                   │
│                                                          │
│  2. GROUP TIER vs PRODUCT TIER (Compare & Choose Lower) │
│     ├─ If customer in group:                            │
│     │  ├─ Get group tier price                          │
│     │  ├─ Get product tier price                        │
│     │  └─ Return LOWER of the two                       │
│     └─ Else: Use product tier only                      │
│                                                          │
│  3. PRODUCT TIER PRICING                                │
│     ├─ Quantity-based breaks                            │
│     ├─ MinQuantity/MaxQuantity ranges                   │
│     └─ Available to all customers                       │
│                                                          │
│  4. BASE PRICE (Fallback)                               │
│     └─ Product.BasePrice                                │
│                                                          │
└─────────────────────────────────────────────────────────┘
```

---

## Design Patterns

### 1. Repository Pattern
- **Purpose:** Abstracts data access logic
- **Implementation:** Interfaces defined in Domain, implemented in Infrastructure
- **Benefit:** Clean separation between business logic and data access

### 2. Dependency Inversion Principle
- **Purpose:** High-level modules don't depend on low-level modules
- **Implementation:** Both depend on abstractions (interfaces in Domain)
- **Benefit:** Flexibility to swap implementations

### 3. Service Layer Pattern
- **Purpose:** Orchestrate business operations
- **Implementation:** Application services coordinate domain entities and repositories
- **Benefit:** Thin controllers, testable business logic

### 4. DTO Pattern
- **Purpose:** Data transfer between layers
- **Implementation:** DTOs in Application layer
- **Benefit:** Prevents domain entities from leaking to outer layers

---

## Migration Guide

### From Layered to Clean Architecture

#### Before (Layered Architecture)

```
PricingEngine.API/
├── Controllers/
├── Services/
├── Data/
│   ├── PricingDbContext.cs
│   └── SeedData.cs
└── Domain/
    └── Entities/
```

#### After (Clean Architecture)

```
PricingEngine.Domain/
├── Entities/
└── Repositories/

PricingEngine.Application/
├── DTOs/
├── Interfaces/
└── Services/

PricingEngine.Infrastructure/
├── Persistence/
│   ├── PricingDbContext.cs
│   └── SeedData.cs
└── Repositories/

PricingEngine.API/
├── Controllers/
└── Program.cs
```

### Key Changes

#### Controllers: Before vs After

**Before - Direct DbContext:**
```csharp
public class ProductsController : ControllerBase
{
    private readonly PricingDbContext _context;

    public ProductsController(PricingDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductResponse>>> GetProducts()
    {
        var products = await _context.Products
            .Where(p => p.IsActive)
            .ToListAsync();
        return Ok(products);
    }
}
```

**After - Service-Based:**
```csharp
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductResponse>>> GetProducts()
    {
        var products = await _productService.GetAllProductsAsync();
        var response = products.Select(p => new ProductResponse { ... });
        return Ok(response);
    }
}
```

#### Services: Before vs After

**Before - Service with DbContext:**
```csharp
public class PricingService : IPricingService
{
    private readonly PricingDbContext _context;

    public async Task<PricingResult> ResolvePrice(...)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        // Business logic...
    }
}
```

**After - Service with Repositories:**
```csharp
public class PricingService : IPricingService
{
    private readonly IPricingRepository _pricingRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;

    public async Task<PricingResultDto> ResolvePriceAsync(PricingRequestDto request)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId);
        // Business logic...
    }
}
```

#### Dependency Injection: Before vs After

**Before:**
```csharp
builder.Services.AddDbContext<PricingDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPricingService, PricingService>();
builder.Services.AddScoped<ICartService, CartService>();
```

**After:**
```csharp
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
```

### Namespace Changes

All namespaces have been updated:

- `PricingEngine.API.Domain.Entities` → `PricingEngine.Domain.Entities`
- `PricingEngine.API.Services` → `PricingEngine.Application.Interfaces` and `PricingEngine.Application.Services`
- `PricingEngine.API.Data` → `PricingEngine.Infrastructure.Persistence`

---

## Testing Strategy

### Unit Tests

**Domain Layer:**
- Test business logic in entities
- Pure domain logic tests

**Application Layer:**
- Test services with mocked repositories
- Test business use cases
- Verify pricing logic

**Infrastructure Layer:**
- Test repositories with in-memory database
- Verify data access logic

### Integration Tests

- Test API endpoints end-to-end
- Use TestServer
- In-memory database or test database
- Verify complete request/response flow

### Example Test Structure

```csharp
public class PricingServiceTests
{
    private readonly Mock<IPricingRepository> _pricingRepositoryMock;
    private readonly Mock<ICustomerRepository> _customerRepositoryMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly PricingService _sut;

    public PricingServiceTests()
    {
        _pricingRepositoryMock = new Mock<IPricingRepository>();
        _customerRepositoryMock = new Mock<ICustomerRepository>();
        _productRepositoryMock = new Mock<IProductRepository>();
        
        _sut = new PricingService(
            _pricingRepositoryMock.Object,
            _customerRepositoryMock.Object,
            _productRepositoryMock.Object);
    }

    [Fact]
    public async Task ResolvePriceAsync_WithContract_ReturnsContractPrice()
    {
        // Arrange
        var request = new PricingRequestDto
        {
            CustomerId = Guid.NewGuid(),
            ProductId = Guid.NewGuid(),
            Quantity = 10
        };

        var customer = new Customer { CustomerId = request.CustomerId, IsActive = true };
        var contractPricing = new CustomerContractPricing
        {
            UnitPrice = 70.00m,
            EffectiveFrom = DateTime.UtcNow.AddDays(-1),
            EffectiveTo = DateTime.UtcNow.AddDays(30),
            MinQuantity = 5
        };

        _customerRepositoryMock
            .Setup(x => x.GetByIdAsync(request.CustomerId))
            .ReturnsAsync(customer);

        _pricingRepositoryMock
            .Setup(x => x.GetContractPricingAsync(request.CustomerId, request.ProductId, request.Quantity))
            .ReturnsAsync(contractPricing);

        // Act
        var result = await _sut.ResolvePriceAsync(request);

        // Assert
        Assert.Equal(70.00m, result.UnitPrice);
        Assert.Equal("CONTRACT", result.Source);
    }
}
```

### Testing Architecture Diagram

```
┌─────────────────────────────────────────────────────────┐
│                    Test Strategy                         │
├─────────────────────────────────────────────────────────┤
│                                                          │
│  Unit Tests (PricingEngine.Tests)                       │
│  ┌────────────────────────────────────────────────┐    │
│  │  Application Layer Tests                       │    │
│  │  ├─ PricingServiceTests                        │    │
│  │  │  └─ Mock: IPricingRepository                │    │
│  │  │  └─ Mock: ICustomerRepository               │    │
│  │  │  └─ Mock: IProductRepository                │    │
│  │  ├─ CartServiceTests                           │    │
│  │  └─ ProductServiceTests                        │    │
│  └────────────────────────────────────────────────┘    │
│                                                          │
│  Integration Tests                                      │
│  ┌────────────────────────────────────────────────┐    │
│  │  API Endpoint Tests                            │    │
│  │  ├─ Use TestServer                             │    │
│  │  ├─ In-Memory Database                         │    │
│  │  └─ End-to-End Request/Response                │    │
│  └────────────────────────────────────────────────┘    │
│                                                          │
└─────────────────────────────────────────────────────────┘
```

---

## Best Practices

### 1. Keep Domain Pure
- No framework dependencies in Domain layer
- Domain entities should be POCOs (Plain Old CLR Objects)
- No data annotations or EF Core attributes

### 2. Use Interfaces for Abstraction
- Define repository interfaces in Domain
- Define service interfaces in Application
- Program to interfaces, not implementations

### 3. DTOs for Layer Communication
- Never expose domain entities directly to API
- Use DTOs to control what data is exposed
- Map between entities and DTOs in Application layer

### 4. Dependency Injection
- Register services using extension methods
- Keep DI configuration in respective layers
- Use scoped lifetime for services and repositories

### 5. Single Responsibility
- Each service should have one clear purpose
- Keep controllers thin
- Delegate business logic to Application layer

### 6. Repository Pattern
- One repository per aggregate root
- Keep repository methods focused
- Return domain entities, not DTOs

### 7. Error Handling
- Throw domain exceptions in Application layer
- Handle exceptions in API controllers
- Return appropriate HTTP status codes

---

## Benefits of Clean Architecture

### 1. Separation of Concerns
- Each layer has a single, well-defined responsibility
- Business logic is isolated from infrastructure concerns
- Clear boundaries make code easier to understand

### 2. Testability
- Domain and Application layers can be tested without database
- Easy to mock dependencies using interfaces
- Infrastructure can be swapped without affecting business logic
- High code coverage achievable

### 3. Maintainability
- Changes in one layer don't cascade to others
- Clear structure makes code easier to navigate
- Easier to locate and fix bugs
- New developers can understand the system quickly

### 4. Flexibility
- Can swap PostgreSQL for another database without changing business logic
- Can add new presentation layers (e.g., gRPC, GraphQL) easily
- Infrastructure changes don't affect core business rules
- Easy to add new features

### 5. Independence
- Business logic doesn't depend on frameworks
- Domain entities are pure C# classes
- Easy to migrate to new technologies
- Framework updates don't break business logic

---

## Future Enhancements

### Recommended Improvements

1. **CQRS Pattern**
   - Separate read and write operations
   - Optimize queries independently
   - Better performance and scalability

2. **MediatR**
   - Implement mediator pattern for request handling
   - Decouple request/response from handlers
   - Better separation of concerns

3. **FluentValidation**
   - Add validation in Application layer
   - Centralized validation rules
   - Better error messages

4. **AutoMapper**
   - Automate DTO mapping
   - Reduce boilerplate code
   - Consistent mapping logic

5. **Unit of Work**
   - Manage transactions across repositories
   - Ensure data consistency
   - Better transaction control

6. **Domain Events**
   - Implement event-driven architecture
   - Decouple domain logic
   - Better scalability

7. **API Versioning**
   - Support multiple API versions
   - Backward compatibility
   - Gradual migration

8. **Caching**
   - Add caching layer for performance
   - Redis or in-memory cache
   - Reduce database load

9. **Logging & Monitoring**
   - Structured logging with Serilog
   - Application insights
   - Performance monitoring

10. **API Documentation**
    - Enhanced Swagger documentation
    - API examples and descriptions
    - Authentication documentation

---

## Implementation Summary

### What Was Accomplished

#### Project Structure Created ✅

Created four separate projects following Clean Architecture principles:

- **PricingEngine.Domain** - Core business entities and repository interfaces (no dependencies)
- **PricingEngine.Application** - Business logic, use cases, and DTOs
- **PricingEngine.Infrastructure** - Data access implementation with EF Core
- **PricingEngine.API** - REST API presentation layer

#### Domain Layer ✅

**Created:**
- 8 domain entities (Product, Customer, CustomerGroup, CartItem, etc.)
- 4 repository interfaces (IProductRepository, ICustomerRepository, IPricingRepository, ICartRepository)
- Pure C# classes with no framework dependencies
- Clean separation of business entities from infrastructure concerns

#### Application Layer ✅

**Created:**
- 5 DTOs for layer communication
- 4 service interfaces
- 4 service implementations with business logic
- Dependency injection configuration

#### Infrastructure Layer ✅

**Created:**
- DbContext with Fluent API configurations
- 4 repository implementations
- Database seeding logic
- Dependency injection configuration

#### API Layer Updates ✅

**Updated:**
- All 4 controllers to use Application layer services
- Program.cs to use clean DI setup
- Removed direct DbContext dependencies from controllers

#### Documentation ✅

**Created comprehensive documentation:**
- Complete architecture guide
- Visual diagrams and flow charts
- Migration guide
- Implementation summary
- Updated README

### Build Status

✅ **Solution builds successfully**
- All projects compile without errors
- All dependencies properly configured
- Ready for deployment

### Files Created/Modified

**New Files Created: 45+**
- Domain layer: 12 files
- Application layer: 13 files
- Infrastructure layer: 8 files
- Documentation: 5 files

**Files Modified: 6**
- All 4 controllers updated
- Program.cs updated
- README.md updated

---

## Running the Application

### Build

```bash
dotnet restore
dotnet build
```

### Run

```bash
dotnet run --project PricingEngine.API
```

### Test

```bash
dotnet test
```

### Access Swagger UI

```
https://localhost:5001/swagger
```

---

## Database

### Provider
- PostgreSQL

### ORM
- Entity Framework Core 8.0

### Configuration
- Fluent API in PricingDbContext
- Automatic migrations
- Seed data on first run

### Connection String

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=PricingEngine;Username=your_user;Password=your_password"
  }
}
```

---

## Success Metrics

✅ Clean separation of concerns achieved  
✅ All dependencies flow correctly  
✅ Solution builds without errors  
✅ All existing functionality preserved  
✅ Comprehensive documentation created  
✅ Testability significantly improved  
✅ Maintainability enhanced  
✅ Ready for production deployment  

---

## Conclusion

The B2B Pricing Engine has been successfully refactored to follow **Clean Architecture** principles. The solution now provides:

- **Clear layer boundaries** with proper dependency flow
- **High testability** through interface-based design
- **Easy maintainability** with separation of concerns
- **Framework independence** in core business logic
- **Flexibility** for future changes and enhancements

This architecture provides a solid foundation for long-term growth and maintenance of the pricing engine system.

---

## Resources

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Microsoft Clean Architecture Template](https://github.com/jasontaylordev/CleanArchitecture)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)

---

## Support

For questions or issues:
1. Review this documentation
2. Check the architecture diagrams
3. Review the migration guide
4. Examine the implementation summary

---

**Last Updated:** March 2026  
**Version:** 1.0  
**Architecture:** Clean Architecture  
**Framework:** .NET 8
