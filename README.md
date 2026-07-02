# 🔧 Smart Maintenance API - Intelligent Field Maintenance Management System

## 📋 Overview

**Smart Maintenance API** is a comprehensive field maintenance management system designed to connect customers, technicians, and management in a single platform. 

### ✨ Key Features

- ✅ **Complete Authentication System** (JWT + Refresh Tokens) with role-based access (Admin, Manager, Technician)
- ✅ **Customer Management** (Registration, Search, Update)
- ✅ **Maintenance Request Management** (Creation, Technician Assignment, Status Tracking)

---

## 🏗️ Architecture

The project follows **Clean Architecture** principles with clear separation of concerns:

```
SmartMaintenance.Sln
   ├─ SM.API                   // Presentation Layer - Web API
   │  ├─ Controllers/             // API Endpoints
   │  ├─ Extensions/
   │  ├─ Filters/
   │  ├─ Program.cs
   │  └─ Shared/
   │
   ├─ SM.Application
   │  ├─ Constants/
   │  ├─ DTOs                     // Data Transfer Objects
   │  │  ├─ Auth/
   │  │  ├─ Common/
   │  │  ├─ Customers/
   │  │  └─ Requests/
   │  ├─ Extensions/
   │  ├─ Interfaces/                 // Repository & Service Contracts
   │  ├─ Specifications/
   │  ├─ Validators
   │  │  ├─ Auth/
   │  │  ├─ Customers/
   │  └─ └─ Requests/
   │
   ├─ SM.Core               // Domain Layer - Entities & Interfaces
   │  ├─ Entities/                // Database Models
   │  └─ Enums/
   │
   ├─ SM.Infra              // Data Layer - Interface Implementation
   │  ├─ Data/                    // DbContext
   │  ├─ Mapping/                 // AutoMapper Profiles
   │  ├─ Migrations/              // EF Migrations
   │  ├─ Repositories/             // Repository Implementations
   │  ├─ Seed/
   │  ├─ Services/                 // Additional Services (Token)
   └─ └─ Settings/                 // JWT Settings
```

### 🧩 Design Patterns Used

- **Repository Pattern** - Database operations abstraction
- **Unit of Work Pattern** - Transaction management
- **Dependency Injection** - Built-in IoC container

---

## 🚀 Tech Stack

| Technology | Purpose |
|------------|---------|
| **.NET 8** | Core Framework |
| **ASP.NET Core Web API** | API Development |
| **Entity Framework Core** | ORM for Database Operations |
| **SQL Server** | Database |
| **JWT Bearer** | Authentication & Authorization |
| **AutoMapper** | Entity to DTO Mapping |
| **FluentValidation** | Data Validation |
| **Swagger/OpenAPI** | API Documentation |

---

## 📊 Core Entities

### 👤 User
```csharp
public class User : IdentityUser<int>
{
    public string FullName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public string? Specialization { get; set; } // For technicians
    public bool IsAvailable { get; set; }       // For technicians
}
```

### 👥 Customer
```csharp
public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }
    public CustomerType Type { get; set; } // Individual or Company
}
```

### 🔧 MaintenanceRequest
```csharp
public class MaintenanceRequest
{
   public int Id { get; set; }
   public required string RequestNumber { get; set; }
   public required string Title { get; set; }
   public required string Description { get; set; }
   public RequestPriority Priority { get; set; }
   public RequestStatus Status { get; set; }   
   public DateTime CreatedAt { get; set; }
   public DateTime? ScheduledDate { get; set; }   
   //foreign keys
   public int CustomerId { get; set; }
   public Customer Customer { get; set; } = null!;   
   public int? AssignedTechnicianId { get; set; }
   public User? AssignedTechnician { get; set; }

}
```

---

## 🔌 API Endpoints

### 🔐 Authentication
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register new user |
| POST | `/api/auth/login` | User login |
| POST | `/api/auth/refresh-token` | Refresh access token |
| POST | `/api/auth/logout` | User logout |
| POST | `/api/auth/change-password` | Change password |

### 👥 Customers
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/customers` | Get all customers (with filtering and pagination) |
| GET | `/api/customers/{id}` | Get customer details |
| POST | `/api/customers/create` | Create new customer |
| PUT | `/api/customers/edit/{id}` | Update customer |
| GET | `/api/customers/{id}/requests` | Get customer requests |

### 🔧 Maintenance Requests
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/requests` | Get all requests (with filtering and pagination) |
| GET | `/api/requests/{id}` | Get request details |
| POST | `/api/requests/create` | Create new request |
| PUT | `/api/requests/{id}/assign` | Assign technician |
| PUT | `/api/requests/{id}/status` | Update request status |

---

## 🚀 Getting Started

### Prerequisites
- [.NET 10 SDK]
- [Postgre SQL]
- [Git]

### Installation Steps

1. **Clone the repository**
```bash
git clone https://github.com/Merozsherif/SmartMaintenance-master.git
cd SmartMaintenance-master
```

2. **Configure the database**
- Update `appsettings.json` in the API project:

```json
{
  "ConnectionStrings": {
    "DatabaseString": "Host=<host>;Port=5432;Database=sm_db;Username=<user_name>;Password=<user_password>;"
  },
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyHereAtLeast32CharactersLong12345",
    "Issuer": "SmartMaintenanceAPI",
    "Audience": "SmartMaintenanceClient",
    "AccessTokenExpiryMinutes": 15,
    "RefreshTokenExpiryDays": 7
  }
}
```

3. **Apply migrations**
```bash
cd SmartMaintenance.API
dotnet ef database update
```

## 📸 Screenshots
**Auth**
<img width="469" height="347" alt="Screen Shot 2026-03-07 at 4 51 32 PM" src="https://github.com/user-attachments/assets/0ee65783-5680-4825-96a8-9b7263269b1b" />

**Customers**
<img width="468" height="342" alt="Screen Shot 2026-03-07 at 4 51 52 PM" src="https://github.com/user-attachments/assets/39d218e6-a8f1-42ba-9d56-02a616fdc731" />

**Requests**
<img width="472" height="341" alt="Screen Shot 2026-03-07 at 4 52 06 PM" src="https://github.com/user-attachments/assets/3f56553d-2f3b-4fa7-94d3-1104f3602745" />

## 📧 Contact



- **Email**: Marwansher3@gmail.com
- **GitHub**: [@Merozsherif](https://github.com/Merozsherif)
- **LinkedIn**: [[Marwan Sherif](https://linkedin.com/in/your-linkedin-username)](https://www.linkedin.com/in/marwan-sherif-518601252/)

**⭐ If you like this project, don't forget to give it a star on GitHub! ⭐**
