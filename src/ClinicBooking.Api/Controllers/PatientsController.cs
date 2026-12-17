using ClinicBooking.Api.Auth;
using ClinicBooking.Api.Dtos.Patients;
using ClinicBooking.Api.Exceptions;
using ClinicBooking.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBooking.Api.Controllers;

[ApiController]
[Route("api/patients")]
[Produces("application/json")]
[Authorize]
public sealed class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService) => _patientService = patientService;

    /// <summary>Admin only: list every patient.</summary>
    [HttpGet]
    [Authorize(Policy = Policies.AdminOnly)]
    [ProducesResponseType(typeof(IReadOnlyList<PatientDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PatientDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await _patientService.GetAllAsync(cancellationToken));

    /// <summary>The signed-in patient's own record.</summary>
    [HttpGet("me")]
    [Authorize(Policy = Policies.PatientOnly)]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PatientDto>> GetMe(CancellationToken cancellationToken)
    {
        var currentUser = User.ToCurrentUser();
        var patientId = currentUser.PatientId
            ?? throw new ForbiddenException("This account is not linked to a patient profile.");

        return Ok(await _patientService.GetByIdAsync(patientId, currentUser, cancellationToken));
    }

    /// <summary>Admin, or the patient themselves.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PatientDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await _patientService.GetByIdAsync(id, User.ToCurrentUser(), cancellationToken));

    /// <summary>Admin only: create a patient record without a login.</summary>
    [HttpPost]
    [Authorize(Policy = Policies.AdminOnly)]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PatientDto>> Create([FromBody] CreatePatientRequest request, CancellationToken cancellationToken)
    {
        var created = await _patientService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
