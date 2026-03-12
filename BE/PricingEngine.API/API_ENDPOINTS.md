# Pricing Engine API Endpoints

Minimal ASP.NET Web API endpoints for the B2B pricing engine.

## Base URL
```
https://localhost:5001/api
```

---

## Endpoints

### 1. GET /products
Get all active products.

**Request:**
```http
GET /api/products
```

**Response:**
```json
[
  {
    "productId": "11111111-1111-1111-1111-111111111111",
    "sku": "WIDGET-A-001",
    "name": "Premium Widget A",
    "description": "High-quality widget for industrial use",
    "basePrice": 100.00
  },
  {
    "productId": "22222222-2222-2222-2222-222222222222",
    "sku": "WIDGET-B-002",
    "name": "Standard Widget B",
    "description": "Standard widget for general purposes",
    "basePrice": 75.00
  }
]
```

---

### 2. GET /customers
Get all active customers.

**Request:**
```http
GET /api/customers
```

**Response:**
```json
[
  {
    "customerId": "cccccccc-cccc-cccc-cccc-cccccccccccc",
    "customerCode": "CUST-001",
    "companyName": "Acme Corporation",
    "email": "orders@acmecorp.com",
    "phone": "+1-555-0101",
    "customerGroupId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
    "customerGroupName": "Gold Partners"
  },
  {
    "customerId": "dddddddd-dddd-dddd-dddd-dddddddddddd",
    "customerCode": "CUST-002",
    "companyName": "TechStart Industries",
    "email": "purchasing@techstart.com",
    "phone": "+1-555-0102",
    "customerGroupId": null,
    "customerGroupName": null
  }
]
```

---

### 3. POST /pricing/resolve
Resolve unit price with decision trace.

**Request:**
```http
POST /api/pricing/resolve
Content-Type: application/json

{
  "customerId": "cccccccc-cccc-cccc-cccc-cccccccccccc",
  "productId": "11111111-1111-1111-1111-111111111111",
  "quantity": 10
}
```

**Response:**
```json
{
  "price": 85.00,
  "source": "GROUP_TIER",
  "referenceId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
  "trace": {
    "customerId": "cccccccc-cccc-cccc-cccc-cccccccccccc",
    "productId": "11111111-1111-1111-1111-111111111111",
    "quantity": 10,
    "resolvedPrice": 85.00,
    "pricingSource": "GROUP_TIER",
    "sourceDescription": "Customer Group Tier Pricing",
    "decision": "✓ Customer group tier pricing applied (lower than product tier): Customer Group Tier Pricing"
  }
}
```

**Decision Trace Examples:**

**Contract Pricing:**
```json
{
  "price": 70.00,
  "source": "CONTRACT",
  "trace": {
    "decision": "✓ Contract pricing found and applied: Contract CNT-2026-001"
  }
}
```

**Group Tier Pricing:**
```json
{
  "price": 85.00,
  "source": "GROUP_TIER",
  "trace": {
    "decision": "✓ Customer group tier pricing applied (lower than product tier): Customer Group Tier Pricing"
  }
}
```

**Product Tier Pricing:**
```json
{
  "price": 90.00,
  "source": "PRODUCT_TIER",
  "trace": {
    "decision": "✓ Product tier pricing applied: Product Tier Pricing"
  }
}
```

**Base Price:**
```json
{
  "price": 50.00,
  "source": "BASE",
  "trace": {
    "decision": "✓ No tier or contract pricing found, using base price: Base Price"
  }
}
```

---

### 4. POST /cart/add
Add product to cart with pricing snapshot.

**Request:**
```http
POST /api/cart/add
Content-Type: application/json

{
  "customerId": "cccccccc-cccc-cccc-cccc-cccccccccccc",
  "productId": "11111111-1111-1111-1111-111111111111",
  "quantity": 10
}
```

**Response:**
```json
{
  "cartItemId": "99999999-9999-9999-9999-999999999999",
  "customerId": "cccccccc-cccc-cccc-cccc-cccccccccccc",
  "productId": "11111111-1111-1111-1111-111111111111",
  "productName": "Premium Widget A",
  "productSKU": "WIDGET-A-001",
  "quantity": 10,
  "resolvedUnitPrice": 85.00,
  "lineTotal": 850.00,
  "priceSource": "GROUP_TIER",
  "pricingReferenceId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
  "addedAt": "2026-03-12T08:58:00Z"
}
```

---

### 5. GET /cart/{customerId}
Get cart items for a customer.

**Request:**
```http
GET /api/cart/cccccccc-cccc-cccc-cccc-cccccccccccc
```

**Response:**
```json
{
  "customerId": "cccccccc-cccc-cccc-cccc-cccccccccccc",
  "items": [
    {
      "cartItemId": "99999999-9999-9999-9999-999999999999",
      "customerId": "cccccccc-cccc-cccc-cccc-cccccccccccc",
      "productId": "11111111-1111-1111-1111-111111111111",
      "productName": "Premium Widget A",
      "productSKU": "WIDGET-A-001",
      "quantity": 10,
      "resolvedUnitPrice": 85.00,
      "lineTotal": 850.00,
      "priceSource": "GROUP_TIER",
      "pricingReferenceId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
      "addedAt": "2026-03-12T08:58:00Z"
    },
    {
      "cartItemId": "88888888-8888-8888-8888-888888888888",
      "customerId": "cccccccc-cccc-cccc-cccc-cccccccccccc",
      "productId": "22222222-2222-2222-2222-222222222222",
      "productName": "Standard Widget B",
      "productSKU": "WIDGET-B-002",
      "quantity": 25,
      "resolvedUnitPrice": 65.00,
      "lineTotal": 1625.00,
      "priceSource": "PRODUCT_TIER",
      "pricingReferenceId": "bbbbbbbb-cccc-dddd-eeee-ffffffffffff",
      "addedAt": "2026-03-12T08:59:00Z"
    }
  ],
  "totalAmount": 2475.00,
  "itemCount": 2
}
```

---

## Testing with Seed Data

The application includes seed data with:
- 5 products
- 4 customers
- 2 customer groups
- Multiple pricing rules (contract, group tier, product tier)

### Test Scenarios

**Scenario 1: Contract Pricing**
```bash
# Enterprise Solutions Ltd buying Widget A (qty 10)
# Expected: $70.00 (CONTRACT)
POST /api/pricing/resolve
{
  "customerId": "ffffffff-ffff-ffff-ffff-ffffffffffff",
  "productId": "11111111-1111-1111-1111-111111111111",
  "quantity": 10
}
```

**Scenario 2: Group Tier Pricing**
```bash
# Acme Corporation (Gold Partner) buying Widget A (qty 10)
# Expected: $85.00 (GROUP_TIER - lower than product tier $90)
POST /api/pricing/resolve
{
  "customerId": "cccccccc-cccc-cccc-cccc-cccccccccccc",
  "productId": "11111111-1111-1111-1111-111111111111",
  "quantity": 10
}
```

**Scenario 3: Product Tier Pricing**
```bash
# TechStart Industries (no group) buying Widget A (qty 15)
# Expected: $90.00 (PRODUCT_TIER, 10-49 tier)
POST /api/pricing/resolve
{
  "customerId": "dddddddd-dddd-dddd-dddd-dddddddddddd",
  "productId": "11111111-1111-1111-1111-111111111111",
  "quantity": 15
}
```

**Scenario 4: Base Price**
```bash
# TechStart Industries buying Tool D (no tiers)
# Expected: $50.00 (BASE)
POST /api/pricing/resolve
{
  "customerId": "dddddddd-dddd-dddd-dddd-dddddddddddd",
  "productId": "44444444-4444-4444-4444-444444444444",
  "quantity": 5
}
```

---

## Running the API

```bash
# Start the application
dotnet run --project PricingEngine.API

# Access Swagger UI
https://localhost:5001/swagger

# Test endpoints
curl https://localhost:5001/api/products
curl https://localhost:5001/api/customers
```

---

## Pricing Decision Flow

```
1. Check CONTRACT pricing
   ├─ Found & valid? → Return contract price ✓
   └─ Not found → Continue to step 2

2. Check if customer has GROUP
   ├─ Has group?
   │  ├─ Get best GROUP_TIER price
   │  ├─ Get best PRODUCT_TIER price
   │  └─ Return LOWER of the two ✓
   └─ No group → Continue to step 3

3. Check PRODUCT_TIER pricing
   ├─ Found tier for quantity? → Return tier price ✓
   └─ Not found → Continue to step 4

4. Return BASE price ✓
```

---

## Response Codes

| Code | Description |
|------|-------------|
| 200 | Success |
| 400 | Bad Request (invalid quantity, etc.) |
| 404 | Not Found (customer/product not found) |
| 500 | Server Error |
