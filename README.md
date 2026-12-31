# Vet Clinic Scheduling: Domain-Driven Design with .NET 8

A distributed veterinary clinic system. Front desk staff schedule appointments, clients confirm them by email, and the schedule updates in real time.

The system is split into three bounded contexts that communicate through RabbitMQ. It is a learning project based on the sample from the Pluralsight course *Domain-Driven Design Fundamentals* (see [Credits](#credits)).

![Front Desk schedule](docs/images/frontdesk-schedule.png)

## Architecture

```mermaid
flowchart LR
    Staff([Clinic staff]) --> FD[Front Desk<br/>Blazor + API]
    Staff --> CM[Clinic Management<br/>Blazor + API]
    Client([Pet owner]) --> VP[Vet Clinic Public<br/>ASP.NET Core MVC]

    FD --> FDB[(FrontDesk DB)]
    CM --> CDB[(ClinicManagement DB)]

    FD <--> MQ{{RabbitMQ}}
    CM --> MQ
    VP <--> MQ
    VP --> Mail[Papercut<br/>test email]
```

| Folder | Responsibility | Design |
|---|---|---|
| `FrontDesk` | Appointment scheduling, the core domain | Rich domain model, Clean Architecture |
| `ClinicManagement` | Clients, patients, doctors and rooms | Mostly CRUD, own database |
| `VetClinicPublic` | Confirmation emails and the confirm link | Small MVC site, no database |
| `SharedKernel` | Base types shared by all three | `BaseEntity`, `ValueObject`, repository interfaces |

In Front Desk and Clinic Management, the API and Infrastructure projects depend on Core. Core contains the domain model and has no database or messaging code.

### Example: booking an appointment

1. The `Schedule` aggregate adds the appointment, flags conflicts and records a domain event.
2. After the save, MediatR dispatches the event. SignalR notifies the browser, and an integration event goes to RabbitMQ.
3. Vet Clinic Public receives the event and emails the client a confirmation link.
4. When the client clicks the link, a message goes back through RabbitMQ and Front Desk marks the appointment as confirmed.

### Where to look in the code

| Concept | File or folder |
|---|---|
| Aggregate root and business rules | [`Schedule.cs`](FrontDesk/src/FrontDesk.Core/ScheduleAggregate/Schedule.cs) |
| Value object | [`DateTimeOffsetRange.cs`](SharedKernel/src/ContosoDdd.SharedKernel/DateTimeOffsetRange.cs) |
| Specifications | [`ScheduleAggregate/Specifications`](FrontDesk/src/FrontDesk.Core/ScheduleAggregate/Specifications) |
| Domain event to integration event | [`RelayAppointmentScheduledService.cs`](FrontDesk/src/FrontDesk.Core/Handlers/RelayAppointmentScheduledService.cs) |
| Message consumers | [`MessageHandlers`](FrontDesk/src/FrontDesk.Api/MessageHandlers) |
| Repository with caching decorator | [`CachedRepository.cs`](FrontDesk/src/FrontDesk.Infrastructure/Data/CachedRepository.cs) |

## Technologies

| Area | Used |
|---|---|
| Backend | .NET 8, ASP.NET Core, FastEndpoints, MediatR, AutoMapper |
| Frontend | Blazor WebAssembly, Telerik UI for Blazor, Kendo UI Scheduler, SignalR |
| Data | SQL Server, Entity Framework Core 8, Ardalis.Specification |
| Messaging | RabbitMQ, MassTransit |
| Testing | xUnit, Moq, FluentAssertions |
| Tooling | Docker Compose, Swagger, Papercut |

## Run the app

### Option 1: Local

**You need:** Windows, the .NET 8 SDK, SQL Server LocalDB and Docker Desktop. Telerik UI for Blazor is a commercial library and may show a trial notice without a license key.

1. Clone the repository and trust the development certificate:

   ```powershell
   git clone https://github.com/luantran-labs/microservices-ddd.git
   cd microservices-ddd
   dotnet dev-certs https --trust
   ```

2. Start RabbitMQ and the test mail server:

   ```powershell
   docker run -d --name ddd-rabbit --hostname ddd-sample-rabbit -p 15672:15672 -p 5672:5672 rabbitmq:3-management
   docker run -d --name papercut -p 25:25 -p 37408:37408 jijiechen/papercut:latest
   ```

3. Start each app in its own terminal, from the repository root:

   ```powershell
   dotnet run --project FrontDesk/src/FrontDesk.Api
   dotnet run --project FrontDesk/src/FrontDesk.Blazor
   dotnet run --project ClinicManagement/src/ClinicManagement.Api
   dotnet run --project ClinicManagement/src/ClinicManagement.Blazor.Host
   dotnet run --project VetClinicPublic/src/VetClinicPublic
   ```

The APIs create and seed their databases on first run.

### Option 2: Docker Compose

```powershell
docker-compose build --parallel
docker-compose up
```

Connection errors are normal for the first minute or two while SQL Server and RabbitMQ start.

### URLs

| App | Local | Docker |
|---|---|---|
| Front Desk | https://localhost:5401 | http://localhost:5100 |
| Front Desk API (Swagger) | https://localhost:5251/swagger | http://localhost:5200/swagger |
| Clinic Management | https://localhost:6151 | http://localhost:6100 |
| Clinic Management API (Swagger) | http://localhost:6250/swagger | http://localhost:6200/swagger |
| Vet Clinic Public | http://localhost:7150 | http://localhost:7100 |
| RabbitMQ (`guest` / `guest`) | http://localhost:15672 | http://localhost:15673 |
| Papercut email | http://localhost:37408 | http://localhost:37409 |

The Front Desk side menu links to the Docker ports. When running locally, use the URLs above.

### Tests

```powershell
dotnet test FrontDesk/FrontDesk.sln
dotnet test ClinicManagement/ClinicManagement.sln
dotnet test SharedKernel/SharedKernel.sln
```

Some Front Desk integration tests need LocalDB.

## More screenshots

**Front Desk API in Swagger**

![Front Desk API in Swagger](docs/images/frontdesk-api-swagger.png)

**RabbitMQ with the apps connected**

![RabbitMQ overview](docs/images/rabbitmq-overview.png)

## My changes to the original sample

- Referenced `SharedKernel` as a local project instead of a published NuGet package.
- Upgraded the Front Desk UI to Telerik UI for Blazor 14 and fixed the breaking changes.
- Renamed the shared namespaces, packages and databases to Contoso.

## Credits

Based on [pluralsight-ddd-fundamentals](https://github.com/ardalis/pluralsight-ddd-fundamentals) by [Steve Smith](https://www.pluralsight.com/authors/steve-smith) and [Julie Lerman](https://www.pluralsight.com/authors/julie-lerman), the sample for their course [Domain-Driven Design Fundamentals](https://www.pluralsight.com/courses/fundamentals-domain-driven-design). The original architecture and domain design are theirs.
