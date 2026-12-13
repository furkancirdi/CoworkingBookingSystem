# Coworking Booking System

A backend for booking rooms and desks in a coworking company that has several branches. It is written in C# with ASP.NET Core Web API, Entity Framework Core and SQLite, and the services are started together with .NET Aspire.

## Projects

The solution is split into two services, each with its own API project and application project:

| Project | What it does |
|---|---|
| `Coworking.API` | REST API for branches, rooms, desks and bookings |
| `Coworking.APP` | Entities, `CoworkingDb` context and EF Core migrations |
| `Users.API` | REST API for users, roles and groups |
| `Users.APP` | Entities, `UsersDb` context and MediatR handlers (create, query, update, delete) for each entity |
| `CORE` | Shared base classes: `Entity`, request/response models and the generic `Service<T>` used by the handlers |
| `CoworkingBookingSystem.AppHost` | Aspire app host |
| `CoworkingBookingSystem.ServiceDefaults` | Health checks, OpenTelemetry and service discovery settings |

Each service has its own SQLite database, so the coworking data and the user data are kept apart.

## Data model

- A **Branch** has a name, address and city. It has many rooms and many desks.
- A **Room** has a name, a capacity and whether it has a projector.
- A **Desk** has a code, a floor number and whether it is private.
- A **Booking** belongs to a branch and reserves either one room or one desk between a start and an end date. It also stores the user id and a status.

Deleting a branch deletes its rooms and desks. A room or desk that still has bookings cannot be deleted.

## Booking rules

When a booking is created or updated, the API checks that:

- the branch exists,
- the start date is before the end date,
- exactly one of `RoomId` or `DeskId` is given, not both and not neither,
- the given room or desk exists.

If no status is sent, the booking is saved as `Active`.

## Endpoints

All controllers follow the same pattern: `GET /api/{name}`, `GET /api/{name}/{id}`, `POST`, `PUT` and `DELETE`.

| Service | Resources |
|---|---|
| Coworking API | `Branches`, `Rooms`, `Desks`, `Bookings` |
| Users API | `Users`, `Roles`, `Groups` |

Both APIs have Swagger UI at `/swagger` in development.

## Running it

You need the .NET 8 SDK.

Start everything through the Aspire host:

```
dotnet run --project CoworkingBookingSystem.AppHost
```

Or run one API on its own:

```
dotnet run --project Coworking.API
dotnet run --project Users.API
```

The Coworking API listens on `http://localhost:5139` and the Users API on `http://localhost:5265` by default. The SQLite files are already in the repo, so there is nothing to set up. To create the coworking database from scratch, delete `CoworkingDB.db` and run:

```
dotnet ef database update --project Coworking.APP --startup-project Coworking.API
```

## What is not done yet

- The Users API is not added to the Aspire host yet, so it has to be started separately.
- There is no login. A booking keeps a `UserId`, but the Coworking API does not check it against the Users API.
- Two bookings for the same room or desk can overlap. There is no time conflict check yet.
- User passwords are stored as plain text. They should be hashed before this is used anywhere real.
