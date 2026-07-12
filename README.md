# 🚀 A3melEhh API - Task Management System

This is my first Web API project! It is a simple Task and Event Management System built to practice Backend development, database relations, and API design.

## 🛠️ Built With 
* **C# & .NET 10 
* **Entity Framework Core** 
* **SQL Server** 
* **Swagger UI** 

## ✨ Features 
* **CRUD Operations:** You can Create, Read, Update, and Delete Tasks and Events.
* **Database Relations:** Tasks are linked to specific Events using Foreign Keys.
* **DTOs (Data Transfer Objects):** Used to shape the data and prevent object cycles.
* **Global Exception Handling:** Custom Middleware to catch errors and return clean JSON messages instead of crashing.

## ⚙️ How to Run (إزاي تشغله عندك)

1. Clone this project to your machine.
2. Update the connection string in `appsettings.json` to match your local SQL Server.
3. Open your terminal and run:
   ```bash
   dotnet run
