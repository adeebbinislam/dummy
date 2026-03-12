# B2B Pricing Engine

A B2B pricing engine built with **Clean Architecture** principles using ASP.NET Core Web API, PostgreSQL, and Entity Framework Core.

## Domain Entities

### Core Entities
- **Product** - Product catalog with base pricing
- **ProductInventory** - Stock tracking (one-to-one with Product)
- **ProductTierPricing** - Quantity-based pricing breaks per product

### Customer Entities
- **CustomerGroup** - Customer groupings for bulk pricing
- **Customer** - B2B customer accounts with optional group membership
- **CustomerGroupPricing** - Quantity-tiered pricing for customer groups
- **CustomerContractPricing** - Time-bounded, customer-specific contracts

### Cart Entity
- **CartItem** - Shopping cart line items with resolved pricing

## Pricing Hierarchy

1. **Contract Price** (highest priority) - Customer + Product specific, time-bounded
2. **Group/Product Tier** - If customer in group, use MIN(best group tier, best product tier)
3. **Product Tier** - Quantity breaks for customers without groups
4. **Base Price** (fallback) - Product.BasePrice

## Technology Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8.0
- PostgreSQL (via Npgsql)
- GUID primary keys
- Data annotations for validation

## Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:

```
PricingEngine.sln
├── PricingEngine.Domain/          # Core business entities and interfaces
│   ├── Entities/                  # Domain entities (Product, Customer, etc.)
│   └── Repositories/              # Repository interfaces
│
├── PricingEngine.Application/     # Business logic and use cases
│   ├── DTOs/                      # Data Transfer Objects
│   ├── Interfaces/                # Service interfaces
│   ├── Services/                  # Service implementations
│   └── DependencyInjection.cs
│
├── PricingEngine.Infrastructure/  # Data access and external concerns
│   ├── Persistence/               # DbContext, migrations, seed data
│   ├── Repositories/              # Repository implementations
│   └── DependencyInjection.cs
│
├── PricingEngine.API/             # Presentation layer (REST API)
│   ├── Controllers/               # API controllers
│   └── Program.cs
│
└── PricingEngine.Tests/           # Unit and integration tests
```

**See [CLEAN_ARCHITECTURE.md](CLEAN_ARCHITECTURE.md) for detailed architecture documentation.**

## Getting Started

1. **Update the PostgreSQL connection string** in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=PricingEngine;Username=your_user;Password=your_password"
     }
   }
   ```

2. **Build the solution**:
   ```bash
   dotnet build
   ```

3. **Run the application**:
   ```bash
   dotnet run --project PricingEngine.API
   ```

4. **Access Swagger UI**:
   ```
   https://localhost:5001/swagger
   ```

The database will be automatically created and seeded with test data on first run.

## Key Features

✅ **Clean Architecture** - Separation of concerns with clear layer boundaries  
✅ **Four-tier pricing hierarchy** - Contract → Group/Product Tier → Product Tier → Base  
✅ **Pricing snapshots in cart** - Prices locked at time of adding to cart  
✅ **Decision trace for transparency** - See why a specific price was applied  
✅ **Quantity tier matching** - Automatic price breaks based on quantity  
✅ **Time-bounded contracts** - Contract pricing with effective dates  
✅ **Group-based pricing** - Special pricing for customer groups  
✅ **Repository pattern** - Clean data access abstraction  
✅ **Dependency injection** - Proper DI setup across all layers
