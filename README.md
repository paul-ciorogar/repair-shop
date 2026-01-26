
## Application Objective
Design a flexible application to manage device repairs, initially focusing on phones, with
the potential to evolve and support various other devices.

## Key Features
### Creation Module
A user interface to create a repair request for a phone, including the ability to input
•
- Phone model
- Client contact
- Country involved
- Start and end dates
- Type of issue

### Phone Repair Monitoring
The phone repair process consists of several phases: Reception, Investigation, Billing, Repair, and Return.
Users should be able to view each phase of the phone repair and update the status as necessary.

# RepairShop
A device repair management system built using a modular monolith architecture with CQRS and event-driven patterns.

## Quick Start

### Using Docker (Recommended)

```bash
# Build and run the application with SQL Server
docker-compose up --build

# Access the application
open http://localhost:5000
```

### Local Development

```bash
# Start SQL Server only
docker-compose up sqlserver -d

# Run the web application
dotnet run --project src/RepairShop.Web

# Access at http://localhost:5000
```

### Database Migrations

```bash
# Apply migrations (run from project root)
dotnet ef database update --project src/RepairShop.Request --startup-project src/RepairShop.Web
```

## Architecture Overview

```
RepairShop/
├── src/
│   ├── RepairShop.Web           # ASP.NET Core MVC (Controllers, Views)
│   ├── RepairShop.Shared        # Event Bus, Domain Events, Common Types
│   ├── RepairShop.Request       # Core Aggregate (RepairRequest lifecycle)
│   ├── RepairShop.Reception     # Bounded Context: Device intake
│   ├── RepairShop.Investigation # Bounded Context: Diagnostics
│   ├── RepairShop.Billing       # Bounded Context: Cost & approval
│   ├── RepairShop.Repair        # Bounded Context: Repair execution
│   └── RepairShop.Return        # Bounded Context: Device handover
└── docker-compose.yml
```

### Repair Workflow

Each repair request flows through 5 phases:

```
Reception → Investigation → Billing → Repair → Return → Completed
```

| Phase | Purpose | Emits | Listens For |
|-------|---------|-------|-------------|
| Request | Aggregate lifecycle | `RequestCreatedEvent` | `DeviceReceivedEvent`, `InvestigationCompletedEvent`, `BillingAcceptedEvent`, `BillingCanceledEvent`, `RepairFinishedEvent`, `DeviceReturnedEvent` |
| Reception | Device intake | `DeviceReceivedEvent` | - |
| Investigation | Diagnostics | `InvestigationCompletedEvent` | - |
| Billing | Cost & approval | `BillingGeneratedEvent`, `BillingAcceptedEvent`, `BillingCanceledEvent` | - |
| Repair | Repair execution | `RepairStartedEvent`, `RepairFinishedEvent` | `BillingAcceptedEvent` |
| Return | Device handover | `DeviceReturnedEvent` | `RepairFinishedEvent`, `BillingCanceledEvent` |

### Module Interactions

```
┌─────────────────────────────────────────────────┐
│              RepairShop.Web                     │
│   Controllers → Command/Query Handlers          │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│           Bounded Context Modules               │
│  Reception | Investigation | Billing | Repair   │
│                                                 │
│  Each module has:                               │
│  - Commands & Handlers                          │
│  - Entities                                     │
│  - DbContext                                    │
│  - Event Handlers                               │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│            RepairShop.Shared                    │
│  InMemoryEventBus | Domain Events | Result<T>   │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│              SQL Server                         │
│  6 DbContexts → Single Database                 │
└─────────────────────────────────────────────────┘
```

## Design Decisions

### Modular Monolith over Microservices

Each repair phase is a separate bounded context with its own:
- Entity models
- Database context
- Command handlers
- Event handlers

**Why?** Provides clear boundaries and separation of concerns while avoiding distributed system complexity. Each module can be extracted to a microservice later if needed.

### CQRS (Command Query Responsibility Segregation)

Commands and queries are separate with dedicated handlers:

```csharp
// Command
public record CompleteReceptionCommand(Guid RequestId, string ReceivedBy, string Condition);
public class CompleteReceptionCommandHandler { ... }

// Query
public record GetRequestQuery(Guid Id);
public class GetRequestQueryHandler { ... }
```

**Why?** Clear separation between read and write operations. Commands change state and publish events; queries are read-only and optimized for display.

### In-Memory Event Bus

Custom event bus for inter-module communication:

```csharp
// Publishing
await _eventBus.PublishAsync(new DeviceReceivedEvent(requestId));

// Handling (registered in DI)
public class DeviceReceivedEventHandler : IDomainEventHandler<DeviceReceivedEvent>
{
    public async Task HandleAsync(DeviceReceivedEvent @event, CancellationToken ct) { ... }
}
```

**Why?** Simple, no external dependencies, sufficient for single-process application. Can be replaced with RabbitMQ/Kafka for distributed scenarios without changing domain code.

### Separate DbContexts per Module

Each bounded context has its own DbContext pointing to the same database:

- `RequestDbContext` - RepairRequest aggregate
- `ReceptionDbContext` - ReceptionRecord
- `InvestigationDbContext` - InvestigationReport
- `BillingDbContext` - BillingRecord
- `RepairDbContext` - RepairRecord
- `ReturnDbContext` - ReturnRecord

**Why?** Loose coupling between modules. Each context only knows about its own tables. Enables future database-per-service if needed.

### Result Pattern for Error Handling

Operations return `Result<T>` instead of throwing exceptions:

```csharp
public class Result<T>
{
    public bool IsSuccess { get; }
    public T Value { get; }
    public string? Error { get; }
}
```

**Why?** Explicit error handling, no hidden control flow, easier to test.

## Configuration

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | `Development` |
| `ConnectionStrings__DefaultConnection` | Database connection string | See docker-compose.yml |

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=RepairShop;User Id=sa;Password=YourStrong@Password123;TrustServerCertificate=True"
  }
}
```

## License

MIT
