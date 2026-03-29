SmartFleet API – Backend
Overview

.NET 8 Web API for managing vehicle insurance claims with authentication and role-based access.

**Tech Stack**
.NET 8 Web API
Entity Framework Core
SQL Server
ASP.NET Identity + JWT
Architecture
Api – Controllers & config
Application – Business logic
Infrastructure – DbContext & migrations
Domain – Entities & enums

**Features**
CRUD operations for claims
Filter & search claims
JWT authentication
Role-based access (Admin / Viewer)

**Endpoints**
POST /api/auth/register
POST /api/auth/login
GET /api/claims
POST /api/claims
PUT /api/claims/{id}
DELETE /api/claims/{id}
Run
Update-Database -Project SmartFleet.Infrastructure -StartupProject SmartFleet.Api

Run the API → https://localhost:7023

**Notes**
Use Authorization: Bearer <token>
Admin = full access, Viewer = read-only
