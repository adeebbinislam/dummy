# B2B Pricing Engine - Angular Frontend

This is an Angular 17+ frontend application for the B2B pricing engine.

## Features

- **Product Pricing Page**: Select customer, product, and quantity to resolve pricing
- **Cart Management**: View and manage cart items for customers
- **Add to Cart**: Add resolved pricing items to customer cart
- **Bootstrap UI**: Modern, responsive UI using Bootstrap 5

## Project Structure

```
src/
├── app/
│   ├── components/
│   │   ├── product-pricing/    # Product pricing page
│   │   └── cart/                # Cart page
│   ├── services/
│   │   ├── customers/           # Customer service
│   │   ├── products/            # Product service
│   │   ├── pricing/             # Pricing service
│   │   └── cart/                # Cart service
│   ├── models/                  # TypeScript interfaces
│   │   ├── customer.model.ts
│   │   ├── product.model.ts
│   │   ├── cart.model.ts
│   │   └── pricing.model.ts
│   ├── app.module.ts
│   ├── app-routing.module.ts
│   └── app.component.*
├── index.html
├── main.ts
└── styles.css
```

## Prerequisites

- Node.js (v18 or higher)
- npm (v9 or higher)
- Angular CLI (v17 or higher)

## Installation

1. Install dependencies:
```bash
npm install
```

2. Install Angular CLI globally (if not already installed):
```bash
npm install -g @angular/cli
```

## Configuration

The application connects to a backend API at `http://localhost:8080`. Update the API URLs in the service files if your backend runs on a different port:

- `src/app/services/customers/customers.service.ts`
- `src/app/services/products/products.service.ts`
- `src/app/services/pricing/pricing.service.ts`
- `src/app/services/cart/cart.service.ts`

## Running the Application

Start the development server:
```bash
npm start
```

Or:
```bash
ng serve
```

Navigate to `http://localhost:4200/` in your browser.

## Building for Production

Build the project:
```bash
npm run build
```

The build artifacts will be stored in the `dist/` directory.

## API Endpoints

The frontend expects the following backend API endpoints:

### Customers
- `GET /api/customers` - Get all customers
- `GET /api/customers/{id}` - Get customer by ID

### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID

### Pricing
- `POST /api/pricing/resolve` - Resolve price for customer/product/quantity

### Cart
- `GET /api/cart/{customerId}` - Get cart for customer
- `POST /api/cart/{customerId}/items` - Add item to cart
- `PUT /api/cart/{customerId}/items/{itemId}` - Update cart item
- `DELETE /api/cart/{customerId}/items/{itemId}` - Remove cart item
- `DELETE /api/cart/{customerId}` - Clear cart

## Technologies Used

- **Angular 17+**: Frontend framework
- **TypeScript**: Programming language
- **Angular HttpClient**: HTTP communication
- **Bootstrap 5**: UI framework
- **RxJS**: Reactive programming

## Pages

### Product Pricing (`/pricing`)
- Select a customer from dropdown
- Select a product from dropdown
- Enter quantity
- Click "Resolve Price" to get pricing details
- View applied discounts and rules
- Add item to cart

### Cart (`/cart`)
- Select customer to view their cart
- View all cart items
- Update item quantities
- Remove items from cart
- Clear entire cart
- Proceed to checkout

## Development

This project was generated with Angular CLI version 17.0.0.

### Code scaffolding

Run `ng generate component component-name` to generate a new component.

### Running tests

Run `ng test` to execute the unit tests via Karma.

## License

MIT
