# Book Store RESTful API - ASP.NET Core

A RESTful API project built using ASP.NET Core for managing books and authors.  
This project demonstrates CRUD operations, attribute routing, API testing using Postman, and HTTP debugging using Fiddler while following RESTful API principles.

---

# Features

- RESTful API implementation
- CRUD operations for Books
- Author resource management
- Association between Books and Authors
- Attribute Routing
- Proper HTTP Status Codes
- JSON Responses
- In-Memory Database
- Swagger Integration
- Postman API Testing
- Fiddler HTTP Debugging
- Input Validation
- Error Handling

---

# Technologies Used

- ASP.NET Core (.NET 10)
- C#
- Swagger / Swashbuckle
- Postman
- Fiddler Classic
- Visual Studio 2026

---

# Project Structure

```text
BookStoreAPI
│
├── Controllers
│   ├── BooksController.cs
│   └── AuthorsController.cs
│
├── Models
│   ├── Book.cs
│   └── Author.cs
│
├── Data
│   └── AppDbContext.cs
│
├── Program.cs
├── appsettings.json
├── BookStoreAPI.csproj
└── README.md
```

---

# API Endpoints

## Books APIs

### Get All Books

```http
GET /api/books
```

### Get Book By ID

```http
GET /api/books/{id}
```

### Create Book

```http
POST /api/books
```

Sample Request Body:

```json
{
  "title": "Atomic Habits",
  "authorId": 1,
  "publicationYear": 2018
}
```

### Update Book

```http
PUT /api/books/{id}
```

Sample Request Body:

```json
{
  "id": 1,
  "title": "Updated Book",
  "authorId": 1,
  "publicationYear": 2020
}
```

### Delete Book

```http
DELETE /api/books/{id}
```

---

## Authors APIs

### Get All Authors

```http
GET /api/authors
```

### Get Author By ID

```http
GET /api/authors/{id}
```

### Create Author

```http
POST /api/authors
```

Sample Request Body:

```json
{
  "name": "James Clear"
}
```

### Get Books By Author

```http
GET /api/authors/{authorId}/books
```

This endpoint demonstrates the relationship between authors and books using RESTful URI routing.

---

# HTTP Status Codes Used

| Status Code | Meaning |
|---|---|
| 200 OK | Successful request |
| 201 Created | Resource created successfully |
| 400 Bad Request | Invalid request data |
| 404 Not Found | Resource not found |

---

# Validation Implemented

- Required book title
- Required author name
- Publication year validation
- Invalid author ID validation
- Proper error responses

---

# Error Handling

The API gracefully handles:
- Invalid IDs
- Missing resources
- Invalid request data
- Validation failures

Example Error Response:

```json
{
  "message": "Book not found"
}
```

---

# Swagger Integration

Swagger UI is enabled for easy API testing and endpoint visualization.

After running the project:

```text
https://localhost:{port}/swagger
```

Swagger allows testing all:
- GET APIs
- POST APIs
- PUT APIs
- DELETE APIs

directly from the browser.

---

# Testing Using Postman

The API was tested using Postman for:

- GET requests
- POST requests
- PUT requests
- DELETE requests
- Error handling
- Invalid request testing
- JSON response verification

Example GET Request:

```http
GET https://localhost:{port}/api/books
```

---

# Debugging Using Fiddler

Fiddler Classic was used to:

- Monitor HTTP traffic
- Inspect HTTP requests
- Inspect HTTP responses
- Verify request methods
- Verify response headers
- Verify status codes
- Debug HTTPS requests
- Analyze JSON responses

---

# RESTful Principles Followed

- Proper HTTP Methods
- Resource-Based URIs
- Stateless Communication
- Standard HTTP Status Codes
- JSON Data Exchange
- Clean Attribute Routing

---

# Sample JSON Response

```json
[
  {
    "id": 1,
    "title": "Harry Potter",
    "authorId": 1,
    "publicationYear": 1997
  }
]
```

---

# How To Run The Project

## Prerequisites

- Visual Studio 2026
- .NET 10 SDK

---

## Steps To Run

### 1. Clone Repository

```bash
git clone <repository-url>
```

### 2. Open Project

Open:

```text
BookStoreAPI.csproj
```

in Visual Studio 2026.

---

### 3. Restore NuGet Packages

If packages are not restored automatically:

Install:

```text
Swashbuckle.AspNetCore
```

Version:

```text
6.6.2
```

---

### 4. Build Solution

```text
Build → Build Solution
```

Shortcut:

```text
Ctrl + Shift + B
```

---

### 5. Run Project

Press:

```text
F5
```

Swagger UI will open automatically.

---

# Testing Checklist

## CRUD Operations
- [x] GET all books
- [x] GET book by ID
- [x] POST create book
- [x] PUT update book
- [x] DELETE book

## Authors APIs
- [x] GET all authors
- [x] GET author by ID
- [x] POST create author
- [x] GET books by author

## Validation
- [x] Required fields validation
- [x] Invalid data handling
- [x] Error responses

## Testing Tools
- [x] Swagger
- [x] Postman
- [x] Fiddler

---

# Learning Outcomes

- Building RESTful APIs using ASP.NET Core
- Implementing CRUD operations
- Using Attribute Routing
- API testing using Swagger and Postman
- HTTP debugging using Fiddler
- Handling validations and exceptions
- Designing RESTful endpoints

---

# Author

Giridhar Gopal

---

# License

This project is created for educational and academic purposes.
