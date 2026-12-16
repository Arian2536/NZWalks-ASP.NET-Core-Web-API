# NZWalks – ASP.NET Core Web API

## Project Overview

NZWalks is a RESTful Web API learning project designed to manage regions and walking trails in New Zealand.

This project is being developed as part of my professional development in C#, .NET and backend software engineering.

## Technologies & Tools

- C#
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- Microsoft SQL Server 2022
- Docker
- Debian Linux
- Visual Studio Code
- DBeaver
- Swagger / OpenAPI
- Git & GitHub

## Current Features

- REST API architecture
- Domain models and entity relationships
- Database integration with Entity Framework Core
- Code First database migrations
- Dependency Injection
- GUID-based resource identification
- Secure local configuration using .NET User Secrets
- HTTP GET endpoints
- HTTP status codes and resource lookup

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/Regions | Retrieve all regions |
| GET | /api/Regions/{id} | Retrieve a region by its ID |

## Project Structure

- Controllers
- Data
- Models/Domain
- Migrations
- Program.cs
- Configuration files

## Development Environment

The project is developed on Debian Linux using Visual Studio Code, with Microsoft SQL Server running inside a Docker container.

DBeaver is used for database administration and Swagger for API testing.

## Development Roadmap

- [x] Project initialization
- [x] Domain models
- [x] Database configuration
- [x] Entity Framework Core migrations
- [x] Retrieve all regions
- [x] Retrieve a region by ID
- [ ] Create, update and delete resources
- [ ] Data Transfer Objects (DTOs)
- [ ] Repository Pattern
- [ ] Asynchronous programming
- [ ] Input validation
- [ ] Authentication and authorization
- [ ] Error handling
- [ ] Automated testing

## Learning & Course Reference

This project follows an ASP.NET Core Web API course by Sameer Saini on Udemy.

It is maintained as a practical learning portfolio to document my progress in backend development and database integration.

## Project Status

Work in progress – continuously updated as new concepts and features are implemented.

## Author

**Hamid Rouhbakhsh**

Software Engineering | C# & .NET | Backend Development

GitHub: https://github.com/Arian2536
