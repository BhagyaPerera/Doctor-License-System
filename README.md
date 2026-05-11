# Doctor License Management System

A full-stack Doctor License Management module built for a Medical SaaS platform.

---

# Backend Setup

## 1. Navigate to Backend

```bash
cd backend
```

---

## 2. Update Connection String

Update the following file:

```text
API/appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=DoctorsLicenseDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

---

## 3. Apply Migrations

Run:

```bash
dotnet ef database update --project Infrastructure --startup-project API
```

---

## 4. Execute Stored Procedures

Run SQL scripts from:

```text
db/StoredProcedures
```

using SQL Server Management Studio (SSMS).

---

## 5. Run Backend

```bash
dotnet run --launch-profile http
```

Swagger URL:

```text
http://localhost:5001/swagger
```

---

# Frontend Setup

## 1. Navigate to Frontend

```bash
cd frontend
```

---

## 2. Install Packages

```bash
npm install
```

---

## 3. Create Environment File

Create:

```text
.env.local
```

Add:

```env
NEXT_PUBLIC_API_URL=http://127.0.0.1:5001/api
```

---

## 4. Run Frontend

```bash
npm run dev
```

Frontend URL:

```text
http://localhost:3000
```

---

# API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/doctors` | Get all doctors |
| GET | `/api/doctors/{id}` | Get doctor by id |
| POST | `/api/doctors` | Create doctor |
| PUT | `/api/doctors/{id}` | Update doctor |
| PATCH | `/api/doctors/{id}/status` | Update doctor status |
| DELETE | `/api/doctors/{id}` | Soft delete doctor |

---

# Technical Decisions

## Why Clean Architecture?

Clean Architecture improves:

- Maintainability
- Scalability
- Separation of concerns
- Testability

---

## Why EF Core + Stored Procedures?

- EF Core is used for CRUD operations
- Stored procedures are used for doctor listing as required by the assignment
- Listing stored procedure handles:
  - Search
  - Filtering
  - Expiry logic

---

## Why Soft Delete?

Soft delete preserves historical data and avoids permanent deletion.

---

# Future Improvements

- Pagination
- Authentication & Authorization
- Unit Tests
- Docker support
- Role-based UI
- Modal dialogs
- Advanced filtering

---

# Tech Stack

## Backend
- .NET 8 Web API
- Clean Architecture
- Entity Framework Core
- FluentValidation

## Frontend
- Next.js
- Tailwind CSS
- TypeScript

## Database
- SQL Server
- Stored Procedures

---

# Features

- Doctor Management CRUD APIs
- Search & Filter
- Status Badges
- Expiry Detection
- Soft Delete
- Validation
- Stored Procedure Integration
- Responsive UI

---

# Author

Bhagya Perera
