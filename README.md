# .NET Microservices Starter

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)
![Build](https://img.shields.io/badge/build-passing-brightgreen?style=flat-square)
![License](https://img.shields.io/badge/license-MIT-blue?style=flat-square)
![Docker](https://img.shields.io/badge/docker-ready-2496ED?style=flat-square&logo=docker)

A production-ready microservices starter template built with ASP.NET Core 8, demonstrating clean architecture, API gateway routing, JWT authentication, and Docker orchestration.

## Architecture

```
                         +------------------+
                         |     Clients      |
                         | (Web/Mobile/CLI) |
                         +--------+---------+
                                  |
                                  v
                         +------------------+
                         |   API Gateway    |
                         |  (Ocelot :5000)  |
                         +--------+---------+
                                  |
                +------- ---------+------------------+
                |                 |                   |
                v                 v                   v
      +---------+------+  +------+---------+  +------+---------+
      | Product Service|  | Order Service  |  |  Auth Service  |
      |   (:5001)      |  |   (:5002)      |  |   (:5003)      |
      +--------+-------+  +-------+--------+  +-------+--------+
               |                   |                   |
               v                   v                   v
        +------+------+    +------+------+      In-Memory
        |  InMemory   |    |  InMemory   |     User Store
        |  Product DB |    |  Order DB   |
        +-------------+    +-------------+
```

## Features

- **API Gateway** -- Ocelot-based gateway with centralized routing and load balancing
- **JWT Authentication** -- Secure token-based auth with configurable expiry
- **Product Service** -- Full CRUD for product catalog management
- **Order Service** -- Order creation and management with line items
- **Entity Framework Core** -- InMemory provider for zero-config demo; swap to SQL Server/PostgreSQL for production
- **Clean Architecture** -- Controllers, Services, and Data layers with proper dependency injection
- **Swagger/OpenAPI** -- Interactive API docs on every service
- **Docker Support** -- Multi-container orchestration via docker-compose
- **Unit Tests** -- xUnit + Moq test coverage

## Tech Stack

| Layer          | Technology                         |
|----------------|------------------------------------|
| Runtime        | .NET 8 (LTS)                       |
| API Gateway    | Ocelot 23.x                        |
| Auth           | JWT Bearer Tokens                  |
| ORM            | Entity Framework Core 8 (InMemory) |
| API Docs       | Swashbuckle / Swagger              |
| Containers     | Docker + docker-compose            |
| Testing        | xUnit, Moq                         |

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (optional, for containerized run)

### Run with Docker

```bash
docker-compose up --build
```

Services will be available at:
- API Gateway: http://localhost:5000
- Product Service: http://localhost:5001/swagger
- Order Service: http://localhost:5002/swagger
- Auth Service: http://localhost:5003/swagger

### Run Locally

Open separate terminals for each service:

```bash
# Terminal 1 - Product Service
cd src/Services/ProductService
dotnet run

# Terminal 2 - Order Service
cd src/Services/OrderService
dotnet run

# Terminal 3 - Auth Service
cd src/Services/AuthService
dotnet run

# Terminal 4 - API Gateway
cd src/ApiGateway
dotnet run
```

### Run Tests

```bash
cd tests/ProductService.Tests
dotnet test
```

## API Endpoints

All endpoints are accessible through the API Gateway at `http://localhost:5000`.

### Auth Service

| Method | Endpoint             | Description          | Auth Required |
|--------|----------------------|----------------------|---------------|
| POST   | /api/auth/register   | Register a new user  | No            |
| POST   | /api/auth/login      | Login and get JWT    | No            |

### Product Service

| Method | Endpoint             | Description              | Auth Required |
|--------|----------------------|--------------------------|---------------|
| GET    | /api/products        | Get all products         | No            |
| GET    | /api/products/{id}   | Get product by ID        | No            |
| POST   | /api/products        | Create a product         | Yes           |
| PUT    | /api/products/{id}   | Update a product         | Yes           |
| DELETE | /api/products/{id}   | Delete a product         | Yes           |

### Order Service

| Method | Endpoint             | Description              | Auth Required |
|--------|----------------------|--------------------------|---------------|
| GET    | /api/orders          | Get all orders           | No            |
| GET    | /api/orders/{id}     | Get order by ID          | No            |
| POST   | /api/orders          | Create an order          | Yes           |

### Example: Authenticate and Create a Product

```bash
# 1. Register
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","email":"admin@example.com","password":"P@ssw0rd!"}'

# 2. Login
TOKEN=$(curl -s -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"P@ssw0rd!"}' | jq -r '.data.token')

# 3. Create Product
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"name":"Widget","description":"A fine widget","price":9.99,"stockQuantity":100}'
```

## Project Structure

```
dotnet-microservices-starter/
├── docker-compose.yml          # Container orchestration
├── src/
│   ├── ApiGateway/             # Ocelot API Gateway (port 5000)
│   ├── Services/
│   │   ├── ProductService/     # Product catalog CRUD (port 5001)
│   │   ├── OrderService/       # Order management (port 5002)
│   │   └── AuthService/        # JWT authentication (port 5003)
│   └── Shared/                 # Shared models and utilities
└── tests/
    └── ProductService.Tests/   # Unit tests
```

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

Please ensure all tests pass before submitting a PR.

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
