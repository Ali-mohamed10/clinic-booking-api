namespace ClinicBooking.Api.Models;

/// <summary>Lifecycle of a booking. The integer values are stored in the database and used by the filtered unique index.</summary>
public enum AppointmentStatus
{
    Booked = 0,
    Completed = 1,
    Cancelled = 2
}

/// <summary>Application roles. Stored as an int and emitted as a JWT role claim.</summary>
public enum UserRole
{
    Patient = 0,
    Doctor = 1,
    Admin = 2
}
