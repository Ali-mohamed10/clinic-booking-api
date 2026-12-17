using ClinicBooking.Api.Dtos.Doctors;
using ClinicBooking.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBooking.Api.Controllers;

[ApiController]
[Route("api/doctors")]
[Produces("application/json")]
public sealed class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService) => _doctorService = doctorService;

    /// <summary>List active doctors, optionally filtered by specialty or clinic.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<DoctorSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DoctorSummaryDto>>> GetAll(
        [FromQuery] string? specialty,
        [FromQuery] int? clinicId,
        CancellationToken cancellationToken) =>
        Ok(await _doctorService.GetAllAsync(specialty, clinicId, cancellationToken));

    /// <summary>One doctor, including their weekly working hours.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(DoctorDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DoctorDetailDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await _doctorService.GetByIdAsync(id, cancellationToken));

    /// <summary>Free slots for one doctor on one day (yyyy-MM-dd). Past and already booked slots are excluded.</summary>
    [HttpGet("{id:int}/slots")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<SlotDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<SlotDto>>> GetSlots(
        int id,
        [FromQuery] DateOnly date,
        CancellationToken cancellationToken) =>
        Ok(await _doctorService.GetAvailableSlotsAsync(id, date, cancellationToken));
}
