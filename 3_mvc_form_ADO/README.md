# Student Management System - CRUD with ADO.NET

A complete CRUD application built with ASP.NET Core MVC and ADO.NET for database operations.

## Features

- **Create**: Add new students with form validation
- **Read**: View all students in a table and individual student details
- **Update**: Edit existing student information
- **Delete**: Remove students with confirmation

## Project Structure

```
├── Controllers/
│   ├── HomeController.cs          # Home page controller
│   └── StudentController.cs       # Handles all CRUD operations
├── Data/
│   └── StudentDAL.cs              # Data Access Layer using ADO.NET
├── Models/
│   ├── Student.cs                 # Student model
│   └── ErrorViewModel.cs          # Error handling model
├── Views/
│   ├── Home/
│   │   └── Index.cshtml           # Landing page
│   ├── Student/
│   │   ├── Index.cshtml           # List all students
│   │   ├── Create.cshtml          # Add new student form
│   │   ├── Edit.cshtml            # Edit student form
│   │   ├── Delete.cshtml          # Delete confirmation
│   │   └── Details.cshtml         # View student details
│   └── Shared/
│       └── _Layout.cshtml         # Main layout
├── Database.sql                   # SQL script to create database
└── appsettings.json              # Configuration (includes connection string)
```

## Setup Instructions

### 1. Database Setup

Run the SQL script in SQL Server Management Studio (SSMS):

```bash
# Open Database.sql and execute it in SSMS
```

This will:
- Create `StudentDB` database
- Create `Students` table with columns: Id, Name, Email, Course, Age
- Insert 3 sample records

### 2. Configure Connection String

Update the connection string in `appsettings.json` if needed:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

**Note:** Adjust the server name based on your SQL Server instance:
- For local instance: `Server=localhost` or `Server=.`
- For named instance: `Server=localhost\\SQLEXPRESS`

### 3. Restore NuGet Packages

```bash
dotnet restore
```

This will install:
- `System.Data.SqlClient` v4.8.6 (for ADO.NET)

### 4. Run the Application

```bash
dotnet run
```

Or press F5 in Visual Studio.

### 5. Access the Application

Navigate to: `https://localhost:5001` (or the port shown in terminal)

Click "Go to Student Management" to access CRUD operations.

## How to Use

### Add Student
1. Click "Add New Student" button
2. Fill in the form (Name, Email, Course, Age)
3. Click "Add Student"

### View Students
- All students are listed in a table on the main page
- Click "Details" to view individual student information

### Edit Student
1. Click "Edit" button next to a student
2. Modify the information
3. Click "Update Student"

### Delete Student
1. Click "Delete" button next to a student
2. Confirm the deletion
3. Student will be removed from database

## Technologies Used

- **ASP.NET Core MVC** (.NET 10.0)
- **ADO.NET** (System.Data.SqlClient)
- **SQL Server** (Database)
- **Bootstrap 5** (UI Framework)
- **Razor Views** (View Engine)

## Database Schema

```sql
CREATE TABLE Students (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Course NVARCHAR(100) NOT NULL,
    Age INT NOT NULL
);
```

## Key Components

### StudentDAL.cs (Data Access Layer)
Implements all database operations using ADO.NET:
- `GetAllStudents()` - Retrieves all students
- `GetStudentById(int id)` - Retrieves single student
- `AddStudent(Student)` - Inserts new student
- `UpdateStudent(Student)` - Updates existing student
- `DeleteStudent(int id)` - Deletes student

### StudentController.cs
Handles HTTP requests and returns appropriate views:
- `Index` - Lists all students
- `Create` - Shows form and handles POST
- `Edit` - Shows form and handles POST
- `Delete` - Shows confirmation and handles POST
- `Details` - Shows student details

## Notes

- The application uses parameterized queries to prevent SQL injection
- Form validation is implemented using data annotations
- Success and error messages are displayed using TempData
- Bootstrap is used for responsive design
