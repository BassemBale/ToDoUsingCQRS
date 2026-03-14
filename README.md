# TodoApp — CQRS & Clean Architecture

A simple .NET application built to practice and demonstrate Clean Architecture and the CQRS (Command Query Responsibility Segregation) design pattern.

## What is this project?

This project is a hands-on implementation of two widely used patterns in modern .NET development:

- **Clean Architecture** — separating the codebase into layers (Domain, Application, Infrastructure, Presentation) where business logic is fully independent from external concerns like databases and frameworks.
- **CQRS** — separating read operations (Queries) from write operations (Commands) using MedatR to keep responsibilities clear and code maintainable.

## Project Structure

```
├── Domain          → Entities, Errors, Interfaces
├── Application     → Commands, Queries, Handlers
├── Infrastructure  → Database, Repositories (EF Core)
└── API             → Controllers, Request/Response models
```

## Tech Stack

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- CQRS (MediaR)
- SqlLite

## Purpose

This project was built for learning purposes to understand how Clean Architecture and CQRS work together in a real .NET application.
