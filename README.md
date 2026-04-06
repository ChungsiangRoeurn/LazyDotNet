# MyApi — ASP.NET Core CRUD API

> A professional and scalable REST API built with **ASP.NET Core 7**, following the **Controller-Service-Repository** pattern for clean architecture and easy maintenance.

![.NET](https://img.shields.io/badge/.NET-7.0-512BD4?style=flat-square&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-11.0-239120?style=flat-square&logo=csharp)
![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=flat-square&logo=swagger)
![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)

---

## ✨ Features

| Feature | Description |
|---|---|
| 🔁 Full CRUD | Create, Read, Update, and Delete operations |
| 🏗️ Layered Architecture | Clean separation: Controllers → Services → Repository |
| 📄 Swagger / OpenAPI | Interactive API docs at `/swagger` |
| 💉 Dependency Injection | Built-in .NET DI for scalable service management |
| ✅ Data Validation | Request validation using Data Annotations |
| 🛡️ Global Error Handling | Consistent error responses across all endpoints |

---

## 📂 Project Structure

```text
MyApi/
├── Controllers/        # HTTP request handlers and routing
├── Models/             # Entities and Data Transfer Objects (DTOs)
├── Services/           # Business logic layer
├── Data/               # DbContext and EF Core migrations
└── Program.cs          # App configuration and service registration
```

---

## 🛠️ Getting Started

### Prerequisites

- [.NET 7.0 SDK](https://dotnet.microsoft.com/download) or higher
- [Git](https://git-scm.com/)
- IDE: [Visual Studio](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### Installation

**1. Clone the repository**
```bash
git clone https://github.com/yourusername/MyApi.git
cd MyApi
```

**2. Restore dependencies**
```bash
dotnet restore
```

**3. Configure the database**

Update the connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MyApiDb;Trusted_Connection=True;"
  }
}
```

**4. Apply migrations (if using Entity Framework)**
```bash
dotnet ef database update
```

**5. Run the application**
```bash
dotnet run
```

The API will be available at `http://localhost:5000`

---

## 🚀 API Reference

> Once running, visit **`http://localhost:5000/swagger`** for the interactive Swagger UI.

### Products Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| `GET` | `/api/product` | Retrieve all products | ❌ |
| `GET` | `/api/product/{id}` | Retrieve a product by ID | ❌ |
| `POST` | `/api/product` | Create a new product | ❌ |
| `PUT` | `/api/product/{id}` | Update an existing product | ❌ |
| `DELETE` | `/api/product/{id}` | Delete a product | ❌ |

### Example Request Body (POST / PUT)

```json
{
  "name": "Mechanical Keyboard",
  "price": 89.99,
  "category": "Electronics"
}
```

### Example Response (200 OK)

```json
{
  "id": 1,
  "name": "Mechanical Keyboard",
  "price": 89.99,
  "category": "Electronics",
  "createdAt": "2024-01-15T10:30:00Z"
}
```

### Error Response Format

```json
{
  "statusCode": 404,
  "message": "Product with ID 99 was not found.",
  "details": null
}
```

---

## 🔧 Technologies Used

- **Framework:** ASP.NET Core 7
- **Language:** C# 11
- **ORM:** Entity Framework Core *(optional — replace with your choice)*
- **Documentation:** Swagger via Swashbuckle
- **Database:** *(e.g., SQL Server / PostgreSQL / SQLite)*

---

## 🧪 Running Tests

```bash
dotnet test
```

---

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/your-feature`
3. Commit your changes: `git commit -m 'Add some feature'`
4. Push to the branch: `git push origin feature/your-feature`
5. Open a Pull Request

---

## 📝 License

Distributed under the **MIT License**. See [`LICENSE`](LICENSE) for more information.

---

> Developed with ❤️ by **JIANGSUNG**
