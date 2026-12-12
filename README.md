# Student Time and Priority Management System

A Windows Forms application for helping students organize academic, work, personal, event, and organisational tasks.

## Technology

- C# and Windows Forms
- .NET Framework 4.8
- Layered architecture
- Local JSON file storage (planned in Infrastructure)
- xUnit tests

## Solution structure

```text
StudentTimeManagement/
├── StudentTimeManagement.csproj          # WinForms presentation layer
├── Form1.cs
├── Program.cs
├── src/
│   ├── StudentTimeManagement.Domain/     # Entities, enums, and domain rules
│   ├── StudentTimeManagement.Application/# Use cases, services, and interfaces
│   └── StudentTimeManagement.Infrastructure/ # JSON storage and technical implementations
└── tests/
    └── StudentTimeManagement.Tests/     # Automated tests
```

## Dependency direction

- Domain has no project dependencies.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- WinForms depends on Application and Infrastructure.
- Tests reference the layers they test.

## Current status

This commit establishes the project structure and project references. Feature classes, JSON persistence, and tests will be implemented incrementally. MyKlass integration is optional and is not required for the core application to work offline.
