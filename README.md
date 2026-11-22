# Student Course API

RESTful management API built with ASP.NET Core Minimal APIs (.NET 10). It extends last week's Student Course API with a sixth property (`department`) and a LINQ filter endpoint. Data lives in an in-memory list and resets when the server restarts.

## Prerequisites

- .NET 10 SDK
- A REST client (Postman, `curl`, or PowerShell)

## Run

```bash
dotnet restore
dotnet run --urls http://localhost:5054
```

## Model

| Property   | Type   | Notes                       |
|------------|--------|-----------------------------|
| id         | int    | Unique, assigned by the API |
| code       | string | Required                    |
| title      | string | Required                    |
| credits    | int    | 1 to 6                      |
| instructor | string | Required                    |
| department | string | Required                    |

Six sample courses are seeded at startup.

## Routes

| Method | Route                                | Success | Errors   |
|--------|--------------------------------------|---------|----------|
| GET    | /api/courses                         | 200     |          |
| GET    | /api/courses/{id}                    | 200     | 404      |
| GET    | /api/courses/department/{department} | 200     |          |
| POST   | /api/courses                         | 201     | 400      |
| PUT    | /api/courses/{id}                    | 200     | 400, 404 |
| DELETE | /api/courses/{id}                    | 204     | 404      |

The department filter uses LINQ (`Where`, `OrderBy`, `ToList`) and is case-insensitive. A department with no matches returns 200 with an empty list.

## Sample JSON (POST and PUT)

```json
{
  "code": "CMPS370",
  "title": "Software Engineering",
  "credits": 3,
  "instructor": "Professor Reed",
  "department": "Computer Science"
}
```

## Validation

POST and PUT return 400 with an `errors` list when code, title, instructor, or department is blank, or credits is outside 1 to 6. PUT, GET by ID, and DELETE return 404 for an ID that does not exist.

## Testing

Run `test-api.ps1` in PowerShell while the server is running to execute the full checklist: GET all, POST, PUT, DELETE, the filter, an invalid POST (400), and a GET on a deleted ID (404). Output from a full run is saved in `test-output.txt`. Screenshots are in `screenshots/`.

On Windows PowerShell, use `curl.exe` instead of `curl`.
