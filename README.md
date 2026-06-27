# BookStore Web API

A robust, enterprise-grade RESTful API for a BookStore, built using **.NET 10**, **C#**, **Entity Framework Core**, and **JWT Authentication**. 

## Requirements Implemented
- **Layered Architecture**: Clear separation of `Domain`, `Infrastructure`, `Application`, and `Web/Controllers` layers.
- **Entity Framework Core**: Code-First approach with a SQL Server `LocalDB`. Database auto-migration is enabled on startup.
- **JWT Authentication & RBAC**: Users can register and login. The *first user to register* automatically becomes an `Admin`. `Admin` users can manage the catalog.
- **RESTful Endpoints**: Dedicated routes for `/api/auth`, `/api/books`, `/api/categories`, `/api/authors`, and `/api/orders`.
- **Advanced Querying & Pagination**: Users can filter books by `category`, `author`, `minPrice`, `maxPrice`, and `search` query. Results are paginated.
- **Global Error Handling**: A centralized `GlobalExceptionMiddleware` intercepts errors and returns clear, structured JSON error responses rather than stack traces.
- **Serilog Integration**: Logs requests, info, and errors to both the Console and rolling log files in `Logs/log.txt`.

## Getting Started

### Prerequisites
- .NET 10 SDK
- SQL Server LocalDB (installed with Visual Studio workloads usually)

### How to Run
1. **Clone** the repository or download the source code.
2. Open a terminal in the root directory (where `BookStoreAPI.csproj` is located).
3. Ensure the connection string in `appsettings.json` points to your active database engine (defaults to `(localdb)\mssqllocaldb` which is typical on Windows).
4. Run the project:
   ```bash
   dotnet run
   ```
5. EF Core Migrations will **automatically apply** on startup, ensuring your database is created and up to date.

### Swagger Documentation
Once the project is running, navigate your browser to `http://localhost:<port>/swagger` (or `https://localhost:<port>/swagger`) to view the interactive API documentation and test endpoints. You can authorize requests via the lock icon by entering the JWT Bearer token you receive from `/api/auth/login`.

## Security 
Passwords are securely hashed via **BCrypt**, and identities are verified via cryptographically signed **JSON Web Tokens (JWT)**.
