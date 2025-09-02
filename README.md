# BookStoreApi
An ASP.NET Core Web API project built with .NET 8, Entity Framework Core, and SQL Server.
This project demonstrates how to create a backend REST API for managing books, implementing CRUD operations with EF Core, and exposing endpoints using Swagger UI.

# Features

Built with ASP.NET Core Web API (.NET 8)

Database integration using Entity Framework Core (EF Core)

SQL Server for persistent storage

CRUD APIs for Books:

Create Book

Read Books / Get by ID

Update Book

Delete Book

Swagger UI for API testing and documentation

Implements Dependency Injection (DI)

Seed data with sample books

# Tech Stack

C# .NET 8

ASP.NET Core Web API

Entity Framework Core

SQL Server

Swagger (Swashbuckle)

# Project Structure

BookStoreApi/
│── Controllers/       # API Controllers
│   └── BooksController.cs
│── Data/              # DbContext + Models
│   └── AppDbContext.cs
│── Program.cs         # App configuration & middleware
│── appsettings.json

# API Endpoints

Base URL: http://localhost:5000/api/books

Method	       Endpoint	          Description
GET	         /api/books	          Get all books
GET	         /api/books/{id}	    Get book by ID
POST	       /api/books	          Add new book
PUT	         /api/books/{id}	    Update book details
DELETE	     /api/books/{id}	    Delete book

# How to Run Locally

1. Clone the repository

git clone https://github.com/saketlucky222/BookStoreApi.git


2. Navigate to project folder

cd BookStoreApi


3. Update SQL Server connection string in appsettings.json

4. Apply migrations & update DB

dotnet ef database update


5. Run the project

dotnet run


6. Open Swagger UI:
   
http://localhost:5000/swagger or http://localhost:5000/swagger/index.html

# Screenshots

Swagger UI

<img width="1916" height="946" alt="image" src="https://github.com/user-attachments/assets/9cacbad7-6efe-47af-98cd-bbbe85c380d5" />




