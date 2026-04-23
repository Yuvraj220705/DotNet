# Task Manager API Project Guide

This document is your complete guide to running, testing, and presenting the TaskManagerAPI project. This project is built using .NET 8 (backwards compatible with .NET 6/7) using C#, Entity Framework Core, SQLite, and Dependency Injection.

## 📂 1. Folder Structure

Here is how the project is organized to ensure **Clean Code** principles:

```text
TaskManagerAPI/
│
├── Controllers/
│   └── TasksController.cs      # Handles incoming HTTP requests and returns JSON responses.
│
├── Data/
│   └── AppDbContext.cs         # Entity Framework Core context class connecting to the DB.
│
├── Models/
│   └── TaskItem.cs             # The data model/entity representing the Database Table.
│
├── Services/
│   ├── ITaskService.cs         # Interface defining what operations are available (Abstraction).
│   └── TaskService.cs          # The actual implementation of business logic & DB calls.
│
├── appsettings.json            # Configuration file holding the Database Connection String.
├── Program.cs                  # The entry point of the app where Dependency Injection is configured.
└── TaskManagerAPI.csproj       # Project configuration and NuGet packages.
```

---

## 🚀 2. Steps to Run the Project

1. **Open a terminal** or command prompt (PowerShell).
2. **Navigate** to your project directory:
   ```powershell
   cd C:\Users\Shree\source\repos\Project_DotNet\TaskManagerAPI
   ```
3. **Run EF Core Migrations**: You need to create the database schema first. Run these commands:
   ```powershell
   dotnet build
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
   *(This creates a `TaskManager.db` SQLite file locally).*
4. **Run the API**:
   ```powershell
   dotnet run
   ```
5. **Open Swagger**: 
   Once the project runs, look at the terminal for the URL (e.g., `http://localhost:5xxx/swagger`). You can interact with the API directly from your browser.

---

## 🧪 3. Example API Requests/Responses (Postman)

By default, the API will run on `http://localhost:5000` or a similar port. Please check your console output.

### 1. Create a New Task (POST)
- **Endpoint**: `POST /api/tasks`
- **Headers**: `Content-Type: application/json`
- **Body (JSON)**:
```json
{
  "title": "Complete C# Project",
  "description": "Finish the TaskManager API for the viva",
  "isCompleted": false
}
```
- **Response** (`201 Created`): Returns the task with its newly generated `id`.

### 2. Get All Tasks (GET)
- **Endpoint**: `GET /api/tasks`
- **Response** (`200 OK`):
```json
[
  {
    "id": 1,
    "title": "Complete C# Project",
    "description": "Finish the TaskManager API for the viva",
    "isCompleted": false,
    "createdAt": "2026-04-23T10:00:00Z"
  }
]
```

### 3. Update a Task (PUT)
- **Endpoint**: `PUT /api/tasks/1`
- **Body (JSON)**:
```json
{
  "title": "Complete C# Project",
  "description": "Finish the TaskManager API for the viva",
  "isCompleted": true
}
```
- **Response** (`204 No Content`): Means successfully updated.

### 4. Get Completed Tasks (GET)
- **Endpoint**: `GET /api/tasks/completed`
- **Response** (`200 OK`): Returns a list of tasks where `isCompleted` is `true`.

---

## 🎓 4. Key Viva / Interview Talking Points

If you need to explain this project to an examiner, focus on these highlights:

* **Entity Framework Core (Code-First Approach)**: Explain that you created C# classes (`TaskItem`) first, and then EF Core automatically created the database tables using Migrations. We used SQLite because it is lightweight and portable.
* **Dependency Injection (DI)**: Mention that you didn't instantiate `TaskService` directly inside the controller using `new TaskService()`. Instead, you registered `ITaskService` in `Program.cs` and injected it into the Controller's constructor. This promotes loose coupling.
* **Service Pattern Interface**: You separated the database operations (Business Logic) from the API Controller (`TasksController`). The Controller only handles HTTP concerns, and the Service handles the data. This makes the code easy to test and maintain.
* **Asynchronous Programming (`async`/`await`)**: Emphasize that all database operations are wrapped in `async/await`. This prevents blocking threads, improving the scalability of the API under heavy loads.
* **LINQ Filtering**: Show the examiner your `/api/tasks/completed` method and how you used `_context.Tasks.Where(t => t.IsCompleted)` to filter data easily.
* **Exception Handling & Status Codes**: Point out the `try-catch` blocks and explain that the API returns standardized HTTP codes: `200 OK` for success, `201 Created` for creations, `400 Bad Request` if validation fails (e.g., empty Title), and `404 Not Found` if a record doesn't exist.
