# Student Time and Priority Management System

A Windows Forms desktop application that helps university students organize academic and non-academic responsibilities, track progress, manage deadlines, and receive reminders.

The application is designed to work locally and offline. It uses JSON files for persistence and does not require a database server or an external university platform.

## Features

- **Account management:** Student registration, login, and password recovery using a one-time recovery code.
- **Secure password storage:** Passwords and recovery codes are stored as PBKDF2-HMAC-SHA256 hashes with individual salts.
- **Task management:** Create, edit, view, filter, and delete tasks.
- **Task categories:** Academic, Work, Personal, Event, and Organisational.
- **Task progress:** Track task status and completion through subtasks.
- **Priority:** Set a manual priority or calculate a deadline-based priority.
- **Calendar:** View tasks by due date and navigate between months.
- **Reminders:** Create custom reminders and schedule automatic reminders based on task deadlines.
- **In-app notifications:** Display due reminders inside the main application while it is running.
- **Profile:** View account information, including the account creation date.
- **Local data storage:** Store account and task data in JSON files under the current Windows user's Local Application Data directory.
- **Data separation:** Task ownership is scoped to the account's unique username, not the student ID field.

## Technology Stack

| Area | Technology |
|---|---|
| Language | C# |
| Desktop UI | Windows Forms |
| Target framework | .NET Framework 4.8 |
| Architecture | Layered architecture |
| Persistence | JSON (DataContractJsonSerializer) |
| Password hashing | PBKDF2-HMAC-SHA256 |
| Automated tests | xUnit |
| IDE | Visual Studio 2022 or compatible version |
| CI | GitHub Actions on Windows |

## Architecture

| Layer | Responsibility |
|---|---|
| **Domain** | Entities, task categories, statuses, priorities, and domain contracts. |
| **Application** | Authentication, registration, task operations, priority calculation, and reminder workflows. |
| **Infrastructure** | JSON persistence and password hashing implementations. |
| **Presentation (Forms)** | Windows Forms screens, navigation, input handling, and visual controls. |
| **Tests** | Automated tests for domain, application, and infrastructure behavior. |

### Dependency direction

- Domain has no dependency on the other application layers.
- Application depends on Domain.
- Infrastructure implements interfaces defined by Application and uses Domain entities.
- The WinForms application composes the services and infrastructure in Program.cs.
- The test project references the components it verifies.

## Repository Structure

    StudentTimeManagement/
    ├── Forms/                                      # WinForms pages and reusable UI controls
    │   ├── UI/                                     # RoundedButton, RoundedProgressBar, UiDrawing
    │   ├── FrmLogin.cs
    │   ├── FrmRegister.cs
    │   ├── FrmForgotPassword.cs
    │   ├── FrmMain.cs
    │   ├── FrmDashboard.cs
    │   ├── FrmTasks.cs
    │   ├── FrmAddEditTask.cs
    │   ├── FrmTaskDetails.cs
    │   ├── FrmCalendar.cs
    │   ├── FrmReminders.cs
    │   ├── FrmProfile.cs
    │   └── FrmSettings.cs
    ├── src/
    │   ├── StudentTimeManagement.Domain/
    │   │   ├── Entities/
    │   │   ├── Enums/
    │   │   └── Interfaces/
    │   ├── StudentTimeManagement.Application/
    │   │   ├── Interfaces/
    │   │   └── Services/
    │   └── StudentTimeManagement.Infrastructure/
    │       ├── Persistence/Json/
    │       └── Storage/
    ├── tests/
    │   └── StudentTimeManagement.Tests/
    │       ├── Application/
    │       ├── Domain/
    │       └── Infrastructure/
    ├── .github/workflows/windows-build.yml
    ├── Program.cs
    └── README.md

## Class Reference

This section describes the implemented classes and their responsibilities. It reflects the current source tree.

### Domain layer

#### Entities

| Class | Responsibility |
|---|---|
| TaskItem | Abstract base entity shared by all tasks. Holds identity, owner, title, description, deadline, priority, status, creation time, subtasks, and reminders. Provides progress, overdue, status, reminder, and creation-timestamp restoration operations. |
| AcademicTask | Represents coursework and academic tasks; stores the related course name. |
| WorkTask | Represents employment tasks; stores workplace and shift start/end times. |
| PersonalTask | Represents personal activities; stores activity type and recurrence information. |
| EventTask | Represents events; stores venue and event start/end times. |
| OrganisationalTask | Represents student-organisation responsibilities; stores organisation name and role. |
| Subtask | Represents a smaller actionable item belonging to a task and tracks its completion state. |
| Reminder | Represents an automatic or custom reminder, including its scheduled time, note, and triggered state. |
| StudentAccount | Represents a student account and stores profile, password-hash, recovery-code-hash, and account-creation metadata. |

#### Enums and contracts

| Type | Responsibility |
|---|---|
| Category | Defines Academic, Work, Personal, Event, and Organisational task categories. |
| Priority | Defines Low, Medium, and High priority values. |
| TaskStatus | Defines Pending, InProgress, and Completed states. |
| ReminderType | Distinguishes Automatic and Custom reminders. |
| IPriorityCalculator | Defines the contract for calculating a task's priority. |

### Application layer

#### Interfaces

| Interface | Responsibility |
|---|---|
| IStorage | Defines loading and saving task collections. |
| IUserRepository | Defines account retrieval, creation, and update operations. |

#### Services and supporting types

| Class / Type | Responsibility |
|---|---|
| IPasswordHasher | Defines the hashing contract used by registration and recovery workflows. |
| IPasswordVerifier | Defines the verification contract used by authentication and recovery workflows. |
| AuthenticationManager | Finds an account by username and verifies the supplied password. |
| RegistrationManager | Validates registration data, creates a hashed password and recovery code, and saves the new account. |
| PasswordRecoveryManager | Verifies a recovery code, resets the password, and rotates the recovery code after successful use. |
| RecoveryCodeGenerator | Generates cryptographically random recovery codes and normalizes their input. |
| PasswordHashResult | Carries a hash, salt, and iteration count between the application and hashing implementation. |
| DeadlinePriorityCalculator | Calculates priority from the time remaining until a task deadline. |
| TaskManager | Loads, filters, creates, updates, deletes, and changes the status of tasks. |
| StudentTaskService | Scopes task operations to the authenticated account's unique username. |
| ReminderManager | Schedules automatic reminders, creates custom reminders, and retrieves due reminders. |

### Infrastructure layer

| Class | Responsibility |
|---|---|
| JsonTaskStorage | Serializes supported task types, subtasks, and reminders to JSON; restores data from a backup when possible. |
| JsonUserRepository | Stores student accounts in JSON, enforces username uniqueness, updates credentials, and supports backup recovery. |
| Pbkdf2PasswordHasher | Implements PBKDF2-HMAC-SHA256 hashing and constant-time hash comparison. |

### Presentation layer

| Form / Control | Responsibility |
|---|---|
| FrmLogin | Accepts login credentials and exposes registration and password-recovery navigation. |
| FrmRegister | Collects and validates new-account details. |
| FrmForgotPassword | Collects username, recovery code, and replacement password. |
| FrmMain | Hosts application pages, navigation, session context, and in-app reminder toasts. |
| FrmDashboard | Displays an overview of the student's tasks and progress. |
| FrmTasks | Lists, searches, filters, and deletes the student's tasks and opens task actions. |
| FrmAddEditTask | Creates and edits tasks, category-specific details, and subtasks. |
| FrmTaskDetails | Displays a selected task, its progress, subtasks, reminders, and delete/edit actions. |
| FrmCalendar | Displays task deadlines in a navigable monthly calendar. |
| FrmReminders | Lists, filters, and creates reminders. |
| FrmProfile | Displays the authenticated student's profile and account information. |
| FrmSettings | Displays the current settings interface. Preference persistence and functional settings are not implemented yet. |
| RoundedButton | Reusable button with custom rounded visual styling and hover states. |
| RoundedProgressBar | Reusable progress bar with custom visual styling. |
| UiDrawing | Shared drawing helpers used by the custom UI controls and rounded panels. |

### Test classes

| Test class | Coverage focus |
|---|---|
| DeadlinePriorityCalculatorTests | Deadline-based priority rules. |
| RegistrationManagerTests | Registration validation and password-recovery behavior. |
| ReminderManagerTests | Automatic/custom reminder scheduling and due-reminder handling. |
| TaskManagerTests | Task creation, retrieval, updates, deletion, and status changes. |
| TaskCategoryTests | Task category and domain behavior. |
| JsonUserRepositoryTests | Account JSON persistence, uniqueness, and backup recovery. |
| JsonTaskStorageTests | Task JSON persistence, including creation timestamps, priority mode, task status, subtasks, and missing-file behavior. |
| Pbkdf2PasswordHasherTests | Password hash generation and verification. |
| InMemoryStorage | In-memory task storage test double. |

## Screenshots

Create a folder named screenshots in the repository root. Save each screenshot using the corresponding form class name:

    screenshots/
    ├── FrmLogin.png
    ├── FrmRegister.png
    ├── FrmForgotPassword.png
    ├── FrmMain.png
    ├── FrmDashboard.png
    ├── FrmTasks.png
    ├── FrmAddEditTask.png
    ├── FrmTaskDetails.png
    ├── FrmCalendar.png
    ├── FrmReminders.png
    ├── FrmProfile.png
    └── FrmSettings.png

When the images are added, embed them in this section using relative Markdown image paths. The repository currently contains no committed form screenshots.

## Getting Started

### Requirements

- Windows 10 or later.
- Visual Studio 2022 (or a compatible version with .NET Framework project support).
- .NET Framework 4.8 Developer Pack / targeting pack.
- NuGet package restore access for the test project.

### Build and run

1. Clone this repository.
2. Open StudentTimeManagement.slnx or StudentTimeManagement.csproj in Visual Studio.
3. Restore NuGet packages if prompted.
4. Set StudentTimeManagement as the startup project.
5. Build the solution in Release or Debug configuration.
6. Run the application.

### Local data location

The application stores data under:

    %LOCALAPPDATA%\StudentTimeManagement\
    ├── users.json
    ├── users.json.bak
    ├── tasks.json
    └── tasks.json.bak

The files are created when the application saves account or task data. Task creation timestamps are retained when tasks are reloaded and edited. Do not commit personal account data or local task files to the repository.

### Run automated tests

Run the tests from Visual Studio Test Explorer, or from a Windows terminal:

    dotnet test tests/StudentTimeManagement.Tests/StudentTimeManagement.Tests.csproj --configuration Release

The GitHub Actions workflow rebuilds the .NET Framework 4.8 WinForms project and runs the xUnit test project on Windows for pushes to main.

## Known Limitations

- Reminder notifications are delivered while the application is running; there is no background notification service after the application closes.
- The Settings screen is currently a presentation interface; settings are not persisted or applied.
- Task and account data are local to the Windows user profile. There is no cloud synchronization or multi-device sharing.
- The Calendar displays tasks by their deadlines; it is not an external calendar integration.
- The current task editor supports up to three subtasks per task.

## Contributors

The following GitHub accounts have authored commits in this repository's history:

| GitHub account | Recorded author |
|---|---|
| [@Aseelcoding](https://github.com/Aseelcoding) | Aseel Ahmed |
| [@risalahleles87-coder](https://github.com/risalahleles87-coder) | Risalah Magadina Leles |
| [@shujaatfida512-cyber](https://github.com/shujaatfida512-cyber) | GitHub account name |
| [@sulaiman206](https://github.com/sulaiman206) | GitHub account name |
| [@fatinafifah19](https://github.com/fatinafifah19) | Added JSON task-storage persistence tests, including round-trip preservation checks. |

This list is based on Git commit authorship, not a verified roster of every member of the academic group. Contributions are represented by changes committed under each contributor's GitHub identity. Add any group member who contributed outside the repository after confirming their preferred name and GitHub account.

## Project Information

This project was developed as an academic group project using C#, Windows Forms, layered architecture, and local JSON persistence.
