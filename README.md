# Student Time and Priority Management System

A Windows Forms application for helping students organize academic, work, personal, event, and organisational tasks.

## Technology

- C# and Windows Forms
- .NET Framework 4.8
- Layered architecture
- Local JSON file storage (implementation planned in Infrastructure)
- xUnit tests targeting .NET Framework 4.8

## Solution structure

```text
StudentTimeManagement/
├── StudentTimeManagement.csproj
├── Program.cs
├── Form1.cs
├── Form1.Designer.cs
├── Forms/
│   └── Controls/
├── Helpers/
├── Resources/
├── src/
│   ├── StudentTimeManagement.Domain/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   ├── Interfaces/
│   │   └── Services/
│   ├── StudentTimeManagement.Application/
│   │   ├── DTOs/
│   │   ├── Interfaces/
│   │   ├── Services/
│   │   ├── UseCases/
│   │   └── Validators/
│   └── StudentTimeManagement.Infrastructure/
│       ├── Configuration/
│       ├── DependencyInjection/
│       ├── Persistence/Json/
│       └── Serialization/
└── tests/
    └── StudentTimeManagement.Tests/
        ├── Common/
        ├── Domain/
        ├── Application/
        └── Infrastructure/
```

## Dependency direction

- Domain has no project dependencies.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- WinForms depends on Application and Infrastructure. Infrastructure should be composed in the application startup/composition root; forms should work with Application abstractions.
- Tests reference the layers they test.

## Current status

The solution and project references establish the initial layered architecture. Folder scaffolding is in place; feature classes, JSON persistence, dependency composition, and automated tests are not implemented yet. The existing WinForms project and its .NET Framework 4.8 target are preserved.

The core application is designed to work offline. Any future university-platform integration is optional and must not be required for core task management.
