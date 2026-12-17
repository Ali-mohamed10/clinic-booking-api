using ClinicBooking.Api.Auth;
using ClinicBooking.Api.Dtos.Appointments;
using ClinicBooking.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBooking.Api.Controllers;

[ApiController]
[Route("api/appointments")]
[Produces("application/json")]
[Authorize]
public sealed class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService) => _appointmentService = appointmentService;

    /// <summary>Book a slot. A patient books for themselves; an admin must send patientId.</summary>
    [HttpPost]
    [Authorize(Roles = "Patient,Admin")]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AppointmentDto>> Book([FromBody] BookAppointmentRequest request, CancellationToken cancellationToken)
    {
        var created = await _appointmentService.BookAsync(request, User.ToCurrentUser(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>The signed-in user's own appointments (patients: theirs, doctors: their schedule, admins: all).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AppointmentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> List([FromQuery] AppointmentQuery query, CancellationToken cancellationToken) =>
        Ok(await _appointmentService.ListAsync(query, User.ToCurrentUser(), cancellationToken));

    /// <summary>One appointment. Only the patient, the doctor or an admin may read it.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AppointmentDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await _appointmentService.GetByIdAsync(id, User.ToCurrentUser(), cancellationToken));

    /// <summary>Cancel an appointment. This frees the slot for someone else.</summary>
    [HttpPatch("{id:int}/cancel")]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AppointmentDto>> Cancel(
        int id,
        [FromBody] CancelAppointmentRequest? request,
        CancellationToken cancellationToken) =>
        Ok(await _appointmentService.CancelAsync(id, request ?? new CancelAppointmentRequest(), User.ToCurrentUser(), cancellationToken));
}
