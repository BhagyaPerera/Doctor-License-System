# Doctor License Management System

A full-stack Doctor License Management module built for a Medical SaaS platform.

---

# Overview

The application allows users to:

- Create doctor license records
- View doctor license records
- Search doctors by name or license number
- Filter doctors by status
- Update doctor details
- Update doctor status
- Soft delete doctor records
- Automatically identify expired licenses

The system follows Clean Architecture principles and uses SQL Server stored procedures for doctor listing operations as required by the assignment.

---

# Tech Stack

## Backend

- .NET 8 Web API
- Clean Architecture
- Entity Framework Core
- FluentValidation
- Swagger / Postman

## Frontend

- Next.js App Router
- TypeScript
- Tailwind CSS

## Database

- SQL Server
- Stored Procedures

---

# Features

## Backend

- Create doctor
- Get all doctors
- Get doctor by id
- Update doctor
- Update doctor status
- Soft delete doctor
- Required field validation
- Duplicate license number prevention
- Expiry status handling
- Async API operations

## Frontend

- Doctor table
- Search by name or license number
- Filter by status
- Status badges
- Add doctor form
- Edit doctor form
- Delete confirmation
- Loading and empty states
- Expired doctor highlighting

## Database

- Doctors table
- Unique license number constraint
- Stored procedure for doctor listing
- Stored procedure for expired doctors
- Search and filtering support
- Expiry logic inside SQL query

---

# Project Structure

```text
Doctor-License-Management
├── backend
├── frontend
├── db
│   └── StoredProcedures
├── screenshots
│   ├── Swagger
│   └── UI
└── README.md
```

---

# Backend Setup

## 1. Navigate to Backend

```bash
cd backend
```

---

## 2. Update Connection String

Update:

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

# Database Setup

## Database Name

Create a SQL Server database named:

```text
DoctorsLicenseDb
```

---

## Stored Procedures

Stored procedure files are located in:

```text
db/StoredProcedures
```

Stored procedures included:

```text
GetDoctors.sql
GetDoctorById.sql
GetExpiredDoctors.sql
```

The `GetDoctors` stored procedure supports:

- Search by doctor name
- Search by license number
- Filter by status
- Expiry logic inside SQL query
- Soft delete filtering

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

The solution is separated into:

```text
Domain
Application
Infrastructure
API
```

---

## Why EF Core + Stored Procedures?

- EF Core is used for CRUD operations
- Stored procedures are used for doctor listing as required by the assignment
- The listing stored procedure handles:
  - Search
  - Filtering
  - Expiry logic

This keeps CRUD operations simple while satisfying the SQL stored procedure requirement.

---

## Why Soft Delete?

Soft delete preserves historical data and avoids permanent deletion.

Instead of removing records from the database, records are marked as deleted using:

```text
IsDeleted = true
```

---

## Why FluentValidation?

FluentValidation keeps request validation clean and separate from controllers and services.

It validates:

- Required fields
- Email format
- Maximum lengths
- Status enum values
- License expiry date rules

---

## Why Stored Procedure Expiry Logic?

The assignment requires expiry logic inside SQL.

The stored procedure returns:

```text
Expired
```

when:

```text
LicenseExpiryDate < Today
```

Otherwise, it returns the stored status.

---

# UI Screenshots

## Doctor Listing Page

![Doctor List](./screenshots/UI/doctor_list.png)

---

## Add Doctor Page

![Add Doctor](./screenshots/UI/add_doctor.png)

---

## Update Doctor Page

![Update Doctor](./screenshots/UI/update_doctor.png)

---

## Search & Filter

![Search By Status](./screenshots/UI/searchbystatus.png)

---

## Delete Doctor

![Delete Doctor](./screenshots/UI/delete_doctor.png)

---

# Swagger Screenshots

## Swagger API

![Swagger](./screenshots/Swagger/swagger.png)

---

## API Schemas

![Schemas](./screenshots/Swagger/schemas.png)

---

# Database Screenshots

## Doctors Table

![Doctors Table](./screenshots/DB/doctor_table.png)

---

# Future Improvements

- Pagination
- Authentication & Authorization
- Unit Tests
- Docker support
- Role-based UI
- Modal dialogs
- Advanced filtering
- Audit logs
- Export doctor list

---

# Author

Bhagya Perera
