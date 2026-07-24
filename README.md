# 🎓 Student Management System

A full-stack **Student Management System** developed using **ASP.NET Core 9 Web API**, **React (Vite)**, **SQL Server**, **JWT Authentication**, and **Role-Based Authorization**.

This project allows administrators to manage student records securely while implementing modern authentication and authorization practices.

---

# 📌 Repository

GitHub Repository:

https://github.com/pankajkhadse/Zest_Stu_M_S_Assignment

---

# 🚀 Features

- 🔐 JWT Authentication
- 👥 Role-Based Authorization (Admin/User)
- 👨‍🎓 Student CRUD Operations
- 🔒 Protected API Endpoints
- 📄 Swagger API Documentation
- 🗄️ SQL Server Database
- ⚡ Entity Framework Core (Code First)
- 💉 Dependency Injection
- 🎨 React + Tailwind CSS Frontend
- 🌐 Axios for API Communication

---

# 🛠️ Technologies Used

## Backend

- ASP.NET Core 9 Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger / OpenAPI
- Dependency Injection

## Frontend

- React
- Vite
- Tailwind CSS
- Axios
- React Router DOM
- React Hot Toast

---

# 📁 Project Structure

```
Zest_Stu_M_S_Assignment
│
├── README.md
│
├── Stu_M_S_Backend
│   ├── Controllers
│   ├── Data
│   ├── DTOs
│   ├── Entities
│   ├── Middleware
│   ├── Migrations
│   ├── Services
│   ├── Program.cs
│   ├── appsettings.json
│   └── Stu_M_S_Backend.sln
│
└── Stu_M_S_Frontend
    ├── src
    ├── public
    ├── package.json
    └── vite.config.js
```

---

# 📥 Clone the Repository

```bash
git clone https://github.com/pankajkhadse/Zest_Stu_M_S_Assignment.git
```

Move into the project directory.

```bash
cd Zest_Stu_M_S_Assignment
```

---

# 📌 Prerequisites

Install the following software before running the project.

- Visual Studio 2022
- Visual Studio Code
- .NET 9 SDK
- SQL Server
- Node.js (18 or later)
- Git

---

# ⚙️ Backend Setup

## Step 1

Open the backend solution in **Visual Studio 2022**.

```
Stu_M_S_Backend.sln
```

---

## Step 2

Restore all NuGet packages.

Visual Studio usually restores them automatically.

Or execute:

```bash
dotnet restore
```

---

## Step 3

Open **appsettings.json**

Update your SQL Server connection string.

Example:

```json
"ConnectionStrings": {
  "StudentManagementDB": "Server=YOUR_SERVER_NAME;Database=StudentManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Replace:

- `YOUR_SERVER_NAME`

with your SQL Server instance.

Example:

```
DESKTOP-XXXXXXX
```

or

```
.\SQLEXPRESS
```

---

## Step 4

Configure JWT Settings inside **appsettings.json**

```json
"AppSettings": {
  "Token": "YourVeryStrongSecretKey",
  "Issuer": "StudentManagementAPI",
  "Audience": "StudentManagementClient"
}
```

---

## Step 5

Apply Entity Framework Migrations.

Open **Package Manager Console**

Run:

```powershell
Update-Database
```

or using the .NET CLI:

```bash
dotnet ef database update
```

This will automatically create the database and required tables.

---

## Step 6

Run the backend project.

Backend API

```
https://localhost:7001
```

Swagger UI

```
https://localhost:7001/swagger/index.html
```

---

# ⚛️ Frontend Setup

Open the frontend folder using **Visual Studio Code**.

```
Stu_M_S_Frontend
```

Install dependencies.

```bash
npm install
```

---

Open

```
src/api/axiosConfig.js
```

Make sure the API URL points to the backend.

```javascript
const API_BASE_URL = "https://localhost:7001";
```

---

Start the React application.

```bash
npm run dev
```

Frontend URL

```
http://localhost:5173
```

---

# 🔐 Authentication Flow

The application uses JWT Authentication.

Workflow:

1. Register a new user.
2. Login with valid credentials.
3. Backend verifies the credentials.
4. Backend generates a JWT Token.
5. Frontend stores the JWT token in Local Storage.
6. Axios automatically sends the token in every protected request.

Authorization Header:

```
Authorization: Bearer YOUR_JWT_TOKEN
```

---

# 👤 Role-Based Authorization

Supported Roles:

- Admin
- User

Admin users can access protected Admin endpoints.

Example:

```
[Authorize(Roles = "Admin")]
```

Users without the Admin role will receive a **403 Forbidden** response.

---

# 📄 API Testing Using Swagger

Open:

```
https://localhost:7001/swagger/index.html
```

Steps:

1. Register a user.
2. Login.
3. Copy the JWT Token returned by the Login API.
4. Click **Authorize** in Swagger.
5. Enter

```
Bearer YOUR_JWT_TOKEN
```

6. Click **Authorize**.
7. Test protected endpoints.

---

# 🗄️ Database

Database Engine:

- SQL Server

ORM:

- Entity Framework Core

Approach:

- Code First

To recreate the database:

```bash
dotnet ef database update
```

---

# 🌐 CORS

Frontend

```
http://localhost:5173
```

Backend

```
https://localhost:7001
```

Ensure both applications are running before testing.

---

# 🔧 Common Issues

## NuGet Packages Missing

```bash
dotnet restore
```

---

## Database Not Created

```bash
dotnet ef database update
```

---

## CORS Error

Verify that:

Backend is running

```
https://localhost:7001
```

Frontend is running

```
http://localhost:5173
```

---

## Swagger Not Opening

Make sure:

- Backend is running successfully.
- Swagger middleware is enabled.
- Browse to:

```
https://localhost:7001/swagger/index.html
```

---

## Build Errors

Clean and rebuild the solution.

Visual Studio

```
Build
→ Clean Solution

Build
→ Rebuild Solution
```

---

# 📚 Concepts Demonstrated

- ASP.NET Core Web API
- REST API Design
- JWT Authentication
- Role-Based Authorization
- Entity Framework Core
- SQL Server
- Dependency Injection
- CRUD Operations
- Swagger Documentation
- React
- Axios
- Tailwind CSS

---

# 👨‍💻 Author

**Pankaj Khadse**

GitHub:

https://github.com/pankajkhadse

Repository:

https://github.com/pankajkhadse/Zest_Stu_M_S_Assignment

---

# ⭐ Thank You

Thank you for reviewing this project.

If you found this project useful, consider giving the repository a ⭐ on GitHub.
