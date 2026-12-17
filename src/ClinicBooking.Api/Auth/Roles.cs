namespace ClinicBooking.Api.Auth;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Doctor = "Doctor";
    public const string Patient = "Patient";
}

public static class Policies
{
    public const string AdminOnly = "AdminOnly";
    public const string DoctorOrAdmin = "DoctorOrAdmin";
    public const string PatientOnly = "PatientOnly";
}
