# Student Time and Priority Management System

A Windows Forms desktop application designed to help students organize academic and non-academic responsibilities in one place. The project is built with C# and follows a layered architecture, with local JSON persistence so the core application can work offline.

## Technology Stack

- **Language:** C#
- **Desktop UI:** Windows Forms
- **Framework:** .NET Framework 4.8
- **Architecture:** Layered architecture (Domain, Application, Infrastructure, UI)
- **Persistence:** Local JSON files
- **Testing:** xUnit

## Main Capabilities

The solution includes implementation for the following areas:

- **Task organization:** Academic, work, personal, event, and organisational task categories.
- **Task details:** Due dates, status, progress, priority, subtasks, and reminders.
- **Priority calculation:** A deadline-based priority calculation service.
- **Local persistence:** JSON repositories for storing users and tasks on the local machine.
- **Authentication:** User registration/login support with PBKDF2 password hashing.
- **User data isolation:** Task operations are scoped to the authenticated user's owner ID.
- **Calendar:** A calendar page connected to the task service.
- **Reminder logic:** Services for scheduling automatic reminders, adding custom reminders, and retrieving due reminders.

> **Implementation note:** Some UI workflows are still in progress. In particular, the Add, Edit, and View Details screens are not yet fully connected to the application services. Reminder delivery also needs end-to-end verification in the running application. The capabilities above describe implemented project logic and connected areas, not a claim that every workflow is complete.

## Architecture

The project separates business rules, application use cases, infrastructure concerns, and the Windows Forms interface.

| Layer | Responsibility |
|---|---|
| **Domain** | Core entities, enums, contracts, and domain rules. |
| **Application** | Application services, use cases, DTOs, and validation. |
| **Infrastructure** | JSON persistence, serialization, and implementation of repository contracts. |
| **UI** | Windows Forms screens and user interaction. |
| **Tests** | Automated tests for domain, application, and infrastructure behavior. |

### Dependency Direction

- Domain is independent of the other layers.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- The UI uses Application services; infrastructure dependencies are composed at application startup.
- Tests reference the layers they verify.

## Repository Structure

```text
StudentTimeManagement/
├── Forms/                         # Windows Forms screens and controls
├── Helpers/                       # UI/helper utilities
├── Resources/                     # Application resources
├── src/
│   ├── StudentTimeManagement.Domain/
│   ├── StudentTimeManagement.Application/
│   └── StudentTimeManagement.Infrastructure/
└── tests/
    └── StudentTimeManagement.Tests/
```

## Getting Started

### Requirements

- Windows
- Visual Studio 2022 (or a compatible Visual Studio version)
- .NET Framework 4.8 Developer Pack
- .NET Framework 4.8 targeting support in Visual Studio

### Build and Run

1. Clone or download this repository.
2. Open the solution file in Visual Studio.
3. Restore any required NuGet packages.
4. Build the solution.
5. Set the Windows Forms project as the startup project and run it.

The application stores its local data under the current user's **Local Application Data** directory, in a `StudentTimeManagement` folder.

## Running Tests

Open the solution in Visual Studio, build the test project, then use **Test > Test Explorer** to discover and run the xUnit tests.

The test project includes coverage for task management, deadline-based priority calculation, registration, reminders, JSON repositories, password hashing, and task categories. Test execution should be verified against the current checkout; a successful CI run has not yet been confirmed.

## Project Status

This is an active academic group project. The layered structure and core services are in place, while parts of the user interface and end-to-end workflows are still being completed and tested.

The application is intended to support offline task management. Integration with external university platforms is optional and is not required for the core application.
