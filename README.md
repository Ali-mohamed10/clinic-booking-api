# Clinic Booking API

An ASP.NET Core 8 REST API for booking clinic appointments. Patients browse doctors and their availability, book a time, and cancel later. Doctors can view their own appointments, and admins can book for a patient. The database stops concurrent requests from taking the same slot.

**Stack:** C# · ASP.NET Core 8 · EF Core 8 · SQL Server · JWT · Swagger · xUnit

[شرح المشروع بالمصري للمقابلة](docs/walkthrough-ar.md)

## Run locally

You need the .NET 8 SDK and either SQL Server LocalDB on Windows or a local SQL Server instance. The repository's Docker Compose file runs SQL Server 2022 on `127.0.0.1:1433` on supported x86-64 hosts. Use fictional data only.

**LocalDB on Windows:** the default connection string already points to `(localdb)\MSSQLLocalDB`. Start the API in PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project src/ClinicBooking.Api --urls http://localhost:5080
```

**Docker on Linux/macOS with Bash:** enter a strong disposable password when prompted. Omit semicolons so the example connection string parses as written.

```bash
read -rsp 'Local SQL Server password: ' MSSQL_SA_PASSWORD; echo
export MSSQL_SA_PASSWORD
docker compose up -d
export ConnectionStrings__Default="Server=127.0.0.1,1433;Database=ClinicBookingDb;User Id=sa;Password=$MSSQL_SA_PASSWORD;TrustServerCertificate=True"
ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/ClinicBooking.Api --urls http://localhost:5080
```

The first SQL Server start can take a moment. If startup cannot connect, wait for SQL Server to accept connections before retrying. In Development, the API applies EF migrations and seeds the demo accounts below. Production does neither by default, never creates the published-password demo accounts, and requires a separate `Jwt__Key` configuration. Do not expose the Development configuration on a network.

Open [Swagger](http://localhost:5080/swagger). Sign in with `POST /api/auth/login` and paste the returned `accessToken` into **Authorize**. These are local demo credentials, not deployment secrets:

| Role | Email | Demo password |
| --- | --- | --- |
| Admin | `admin@clinic.demo` | `Admin@12345` |
| Doctor | `doctor@clinic.demo` | `Doctor@12345` |
| Patient | `patient@clinic.demo` | `Patient@12345` |

### Try a booking

1. Pick an active doctor with `GET /api/doctors`. Use the doctor's weekly hours to pick a future date.
2. Request `GET /api/doctors/{id}/slots?date=YYYY-MM-DD` and copy an available start time.
3. As the demo patient, send `POST /api/appointments` with `doctorId` and `startsAt`. Copy the returned appointment `id`. Booking the same slot again returns `409 Conflict`.
4. `PATCH /api/appointments/{id}/cancel` with `{"reason":"Rescheduling"}`. The cancelled booking remains in history, and the slot can be booked again.

The [HTTP examples](src/ClinicBooking.Api/ClinicBooking.Api.http) use a date and an appointment ID you can replace with the available slot and actual booking ID.

## API map

| Route | Access and purpose |
| --- | --- |
| `POST /api/auth/login`, `POST /api/auth/register` | Public; login or create a patient account |
| `GET /api/clinics`, `GET /api/doctors`, `GET /api/doctors/{id}` | Public; browse clinics, doctors and working hours |
| `GET /api/doctors/{id}/slots` | Public; free slots for the day |
| `POST /api/appointments` | Patient for self; admin on behalf of a patient |
| `GET /api/appointments`, `GET /api/appointments/{id}` | Patient's own, doctor's assigned, or admin's view |
| `PATCH /api/appointments/{id}/cancel` | Owning patient, assigned doctor or admin; future bookings only |
| `GET /api/patients/me` | Patient's own profile |
| `GET /api/patients`, `POST /api/patients` | Admin; list or add patient records |
| `GET /api/patients/{id}` | Admin or the patient on that record |
| `GET /health` | Process liveness only, not a database readiness check |

## Design decisions

- **Keep HTTP and business rules separate.** Controllers bind and validate DTOs. Services enforce booking rules and caller ownership. EF Core maps entities, relationships and indexes. Password hashes are never part of a response DTO.
- **Make the database settle the race.** A friendly pre-check is useful, but two requests can both see a free slot. A unique index on `(DoctorId, StartsAt)` filtered by `[Status] <> 2` permits only one non-cancelled booking per doctor and slot. The service translates a uniqueness conflict into HTTP `409`.
- **Cancel without deleting.** Cancellation updates status, time and reason. The row remains visible in history, but the index no longer counts it. Status is also an optimistic concurrency token, so a cancellation with stale state cannot overwrite one already saved.
- **Authorize by identity, not request data.** Patient identity comes from JWT claims, not a supplied patient ID. Role checks decide what operations are allowed; ownership checks limit which booking rows each caller may access.
- **Use a fixed schedule grid.** Working-hour windows and one slot length per doctor generate available start times. Slots and times use UTC throughout this demo. The rule covers a doctor's slot, not cross-doctor collisions for a patient or arbitrary overlapping intervals.

## Tests and migrations

```bash
dotnet test -c Release
```

The suite covers slot generation, authorization boundaries, credential handling, rejected duplicate bookings (including inserts that bypass services), cancellation/rebooking, and the Development-only demo policy. SQLite in memory is used for relational tests because it enforces the unique index; EF's non-relational in-memory provider does not. The production provider is SQL Server. The SQL Server migration can be compiled and reviewed without a running database:

```bash
dotnet tool restore
ASPNETCORE_ENVIRONMENT=Development dotnet ef migrations script --project src/ClinicBooking.Api --idempotent
```

On Windows PowerShell, set `$env:ASPNETCORE_ENVIRONMENT = 'Development'` before that command. See `src/ClinicBooking.Api/Migrations` for the generated migration and model snapshot.

For a live HTTP check, start the local SQL Server and API as above, then run `python3 scripts/smoke.py` with Python 3. The check uses the local demo patient and verifies validation, role restrictions, two competing booking requests, cancellation and rebooking. Use it only on a disposable demo database.

## Interview notes and limits

This is a portfolio demo, not a production clinic system. The initial migration adds fictional sample clinics, doctors, patients and bookings. The project has no appointment completion endpoint, schedule editing, patient-level overlap policy, refresh-token flow, reminders, or pagination. A real deployment also needs clinic-local scheduling and DST handling, access audit, abuse protections, and a reviewed way to provision users without demo data.

Start with the [Egyptian Arabic walkthrough](docs/walkthrough-ar.md), then run the four-step demo and inspect the SQL constraint before an interview. The code is a sample to study and extend, not a claim of production experience.
