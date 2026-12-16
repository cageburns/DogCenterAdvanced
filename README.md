# DogCenter

DogCenter is an ASP.NET Core MVC web application designed for a dog training and care center offering diverse services.

**Live demo:** https://dogcenter-aretecexhzfra4ce.polandcentral-01.azurewebsites.net (The instance is free, so the first load may take a bit longer and show error 503 before it warms up.)

The project is a continuation of the application developed for the ASP.NET Fundamentals course at SoftUni, now expanded for the Advanced course.

## Project overview and purpose

DogCenter is a centralized system that combines a public-facing website with an internal management application, allowing visitors to explore the service offerings of the center, employees to manage its operations and customers to access information about their dogs and enroll them in scheduled services.

The application offers the following functionalities:

- Visitors can browse the company home page, about page, service categories and upcoming scheduled sessions.
- Administrators can manage owner records, dog profiles, the service catalog, scheduled sessions, enrollments and user accounts, approve or reject enrollment requests and track attendance, archive and restore records, preserving historical information while keeping active records accessible in daily operations.
- Doctors can access owner and dog profiles and manage the dogs’ medical records.
- Customers can access their personal profiles, update their contact information, view their dogs and medical records and submit or cancel enrollment requests.

The application also provides search, filtering and pagination functionalities to facilitate navigation and management of records.

## Technologies and architecture

This project uses the following technologies:

- ASP.NET Core MVC
- Razor Views
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- .NET 10
- Bootstrap, CSS and JavaScript
- xUnit, Moq and Coverlet

The application is organized into the following areas:

- **Controllers** – Handle user requests, determine which actions the application should perform and return the appropriate responses.
- **Services** – Handle the business logic behind the actions, including validation of business rules and retrieving and updating information in the database.
- **Data** – Contains the database context, entity relationships and migrations used to create and update the database structure, including seeding sample data.
- **Models** – Define the entities stored in the database and the ViewModels used to display and submit information through the application.
- **Views** – Contain the Razor views that control what users see and allow them to interact with the application.
- **Areas/Admin** – Contains the administrative controllers, ViewModels and views, separating administrative functionality from the rest of the application.
- **Areas/Identity** – Contains the ASP.NET Core Identity functionality for registration, login and account management.
- **Configuration** – Contains the logic used to initialize user roles and demo accounts.

The business logic is separated from the controllers through a service layer consisting of six services: OwnerService, DogService, MedicalRecordService, ServiceService, ScheduleService and EnrollmentService.

Service interfaces and dependency injection are used to reduce dependencies between components and facilitate unit testing. ViewModels separate the information required by individual pages and forms from the underlying database entities.

Shared layouts, partial views and Razor sections are used to maintain a consistent user interface across the application.

## Entity models and relationships

The data model is built around dogs, their owners and the services offered by the center.

- **Owner** – Represents a customer of the dog center. An owner can have multiple dogs and can be linked to a registered user account.
- **Dog** – Represents a dog registered at the center. Each dog belongs to an owner and can have multiple medical records and service enrollments.
- **MedicalRecord** – Stores information about vaccinations, treatments and other medical events associated with a dog.
- **Service** – Represents a service offered by the center, including its category, price, description, duration and capacity, where applicable.
- **Schedule** – Represents an individual scheduled session of a service, including its start and end times, location and capacity.
- **DogSchedule** – Represents the enrollment of a dog in a scheduled session, including its enrollment status and attendance.

The relationships between the entities are configured in `ApplicationDbContext` using Entity Framework Core Fluent API.

An owner can have multiple dogs, a dog can have multiple medical records, and a service can have multiple scheduled sessions. Dogs and scheduled sessions have a many-to-many relationship implemented through the DogSchedule entity.

The Owner entity also has an optional one-to-one relationship with an ASP.NET Core Identity user.

## Authentication and authorization

DogCenter uses ASP.NET Core Identity for user registration, login, account management and role-based authorization.

The application distinguishes between three user roles:

- **Admin** – Responsible for managing owners, dogs, services, scheduled sessions, enrollments, users and roles. Administrators can also access medical records.
- **Doctor** – Responsible for managing medical records and has access to owner and dog profiles.
- **User** – Represents a customer of the center and has access to their own profile, dogs, medical records and enrollments. Can edit their contact information and enroll and unenroll their dog(s) in sessions.

Public visitors can browse the website, service catalog and current schedule without registering.

Authorization is enforced through role-based authorization attributes and additional server-side ownership checks.

Newly registered users do not automatically receive a role. An administrator assigns the appropriate role and links customer accounts to the corresponding owner records.

Since no SMTP configuration is provided, registration confirmation is handled through the default Identity demo workflow, which allows users to confirm their accounts on the website after registering.

## Scheduling and enrollments

Administrators can create scheduled sessions for services with a defined duration and capacity.

Customers can request enrollment of their dogs in scheduled sessions. Enrollment requests remain pending until approved or rejected by an administrator. Administrators can also enroll dogs directly.

Only approved enrollments count towards the capacity of a session. The application validates enrollment availability, prevents duplicate enrollments and restricts cancellations after a session has started.

Administrators can record attendance and access historical sessions. Customers can view the status and attendance history of their own dogs' enrollments.

## Archiving and restoration

Archiving functionality is available for Owners, Dogs, MedicalRecords and Services.

Archived records are retained in the database and can be restored when necessary. This allows historical information to be preserved without displaying inactive records in the default management lists and allows for the development of a future reporting functionality.

Archiving an owner also archives their dogs and related medical records, while archiving an individual dog affects its medical records. Additional business rules prevent archiving owners, dogs or services with outstanding enrollments or scheduled sessions.

Scheduled sessions and their associated enrollments are automatically classified as current or past based on the session's end date and time. Historical information, including enrollment statuses and attendance, remains accessible through the Current, Past and All filters, depending on the user's role.

Permanent deletion remains available for selected entities to allow the removal of incorrectly created records. Services with associated scheduled sessions cannot be permanently deleted.

## Data validation and error handling

The application implements client-side and server-side validation through data annotations, custom validation attributes and service-level business rules. Database relationships and constraints help maintain the integrity of the stored information.

Security mechanisms include ASP.NET Core Identity, role-based authorization, ownership verification, antiforgery token validation, parameterized Entity Framework Core queries and Razor's default HTML encoding.

The application handles invalid requests and business logic exceptions through validation messages, notifications and custom error pages for HTTP status codes 400, 403, 404 and 500.

## Database setup and migrations

The `ApplicationDbContext` inherits from `IdentityDbContext`, allowing both application data and user authentication information to be stored in the same database.

Entity Framework Core migrations are used to create and update the database structure.

The migrations also seed fictional sample data for owners, dogs, medical records, services, scheduled sessions and enrollments, allowing the application's functionality to be tested immediately after setup. The demo data includes historical and upcoming sessions, different enrollment statuses, attendance records and sessions with different levels of capacity utilization.

Three test user accounts are also seeded through migrations. Their respective roles are assigned during application initialization.

Note: The database connection is configured through ConnectionStrings:DefaultConnection. Database credentials are not included in the repository and must be configured locally.

## Running the application

### Prerequisites

- .NET 10 SDK installed
- A valid SQL Server instance accessible from the application

### Configure the database connection

The application uses `ConnectionStrings:DefaultConnection`. The connection string must be configured for the local SQL Server instance in User Secrets.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=DogCenterAdvanced;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

### Optional administrator account configuration

In addition to the preconfigured demonstration accounts (information below), a personal administrator account can be configured through User Secrets.

Add the following section alongside the existing database connection configuration:

```json
"SeedAdmin": {
    "Email": "admin@example.com",
    "Password": "YourSecurePassword123!"
}
```

The account is created, if it does not already exist, and assigned the Admin role when the application starts in the Development environment.

This configuration is optional and is not required when using the preconfigured demonstration accounts.

### User Secrets Example

If both the database connection and the local admin are added, the User Secrets should be structured as below:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_CONNECTION_STRING"
  },
  "SeedAdmin": {
    "Email": "admin@example.com",
    "Password": "YourSecurePassword123!"
  }
}
```

### Application initialization

Restore the NuGet packages from the NuGet Package Manager if this has not been done automatically.

Build the solution.

### Apply EF Core migrations

Apply the existing migrations using the Package Manager Console (`Update-Database`) or the .NET CLI from the project directory (`dotnet ef database update`). This creates the database structure and inserts the sample data.

### Run the application

After a successful build and application of the migrations, run the application. The home page, service catalog and current schedule will be available without login.

To access the management and customer functionality, use one of the preconfigured test accounts, or set up a local admin, as explained above to be able to assign other roles to newly registered login accounts.

### Test accounts

For evaluation purposes, three accounts are available with different roles. To avoid publishing the passwords in plain text, they are based on my SoftUni username. Replace `username` in the password patterns below with my exact SoftUni username, preserving capitalization.

| Role | Email | Password |
|---|---|---|
| Admin | admin@dogcenter.test | `username@Admin2026!` |
| Doctor | doctor@dogcenter.test | `username@Doctor2026!` |
| User | user@dogcenter.test | `username@User2026!` |

The User account is linked to the demo owner Elena Fischer and her dog Onyx.

Alternatively, a new account can be registered and confirmed using the default ASP.NET Core Identity workflow. An admin must then assign the appropriate role (Admin, Doctor, User). If the assigned role is a User, the login account can be linked to an owner record.

The test accounts are provided for examination purposes only.

## Unit testing

The solution contains a dedicated unit testing project, `DogCenterAdvanced.Tests`.

The tests use xUnit, the Entity Framework Core InMemory provider and Moq to test business logic and selected controller actions independently of the application's SQL Server database.

The 99 tests cover entity management, search and filtering, validation, ownership verification, scheduling, enrollments, capacity restrictions, archiving and restoration.

Local code coverage measurements using Coverlet indicate approximately 72% combined line coverage across the six application services.

## Deployment

The application is deployed on Microsoft Azure using Azure App Service (on Linux) and Azure SQL Database.

## Future development

DogCenter is intended to evolve into a more comprehensive management application that will allow both customers and center personnel to manage additional aspects of the center's operations, including payments, prepaid service balances and extended booking functionality.

### Love your dog :black_heart:
