# User Management API

This project is a basic ASP.NET Core Web API for managing employee and internal user records for TechHive Solutions.

## Features
- Get all users
- Get a single user by ID
- Create a new user
- Update an existing user
- Delete a user

## Project Structure
- `Models/User.cs` defines the user model
- `Controllers/UsersController.cs` contains the CRUD endpoints
- `Program.cs` configures the API and controller pipeline

## Run the API
From the project folder:

```bash
dotnet run --project "C:\Users\Andy\VSApps\UserManagementAPI\UserManagementAPI.csproj"
```

Then request endpoints using HTTPS at:

```text
https://localhost:5001/api/users
```

## API Endpoints
### GET /api/users
Returns the full list of users.

### GET /api/users/{id}
Returns one user by ID.

### POST /api/users
Creates a new user.

Example body:

```json
{
  "firstName": "Sarah",
  "lastName": "Kim",
  "email": "sarah.kim@techhive.com",
  "department": "Finance"
}
```

### PUT /api/users/{id}
Updates an existing user.

### DELETE /api/users/{id}
Removes a user by ID.

## Validation and testing
The developer verified the project builds successfully with `dotnet build`.
The developer also started the API locally and tested the CRUD flow with HTTP requests.
The app responded correctly on the GET and error-handling paths, and the controller logic supports the full create, read, update, and delete lifecycle.

## Debugging and fixes implemented
The developer reviewed the original API behavior, identified the root causes, and applied targeted fixes:
- Added validation for empty required values and malformed email addresses before creating or updating users.
- Added try-catch blocks around each controller action so unexpected failures return a 500 response instead of crashing the app.
- Improved the retrieval logic by returning a copy of the in-memory collection to keep list access safer and more predictable.
- Kept duplicate-email checks while preventing mismatched IDs and invalid payloads from being processed.

## How the API improved
The developer created the project scaffold, replaced the template weather forecast sample with a real user management API, added a strongly typed user model, implemented controller-based CRUD logic, and included robust validation for required fields, duplicate emails, and malformed email addresses.
The developer also ensured the application startup configuration was correctly set so the controllers and API endpoints can run in ASP.NET Core and fail gracefully when something unexpected occurs.
