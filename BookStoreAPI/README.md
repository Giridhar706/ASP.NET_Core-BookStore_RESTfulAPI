# Book Store RESTful API - ASP.NET Core

RESTful API project for managing books and authors using ASP.NET Core.

## Features
- CRUD operations for books
- Author management APIs
- Attribute routing
- In-memory database
- Validation and error handling
- Swagger integration
- Postman testing
- Fiddler debugging

## Endpoints

### Books
- GET /api/books
- GET /api/books/{id}
- POST /api/books
- PUT /api/books/{id}
- DELETE /api/books/{id}

### Authors
- GET /api/authors
- GET /api/authors/{id}
- POST /api/authors
- GET /api/authors/{authorId}/books

## Sample POST Request

{
  "title": "Atomic Habits",
  "authorId": 1,
  "publicationYear": 2018
}

## Status Codes
- 200 OK
- 201 Created
- 400 Bad Request
- 404 Not Found