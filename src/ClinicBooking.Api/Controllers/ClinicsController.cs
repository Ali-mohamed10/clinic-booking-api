using ClinicBooking.Api.Dtos.Clinics;
using ClinicBooking.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBooking.Api.Controllers;

[ApiController]
[Route("api/clinics")]
[Produces("application/json")]
public sealed class ClinicsController : ControllerBase
{
    private readonly IClinicService _clinicService;

    public ClinicsController(IClinicService clinicService) => _clinicService = clinicService;

    /// <summary>List clinics with how many active doctors each one has.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<ClinicDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClinicDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await _clinicService.GetAllAsync(cancellationToken));
}
