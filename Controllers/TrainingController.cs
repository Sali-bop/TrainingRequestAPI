using Microsoft.AspNetCore.Mvc;
using TrainingRequestAPI.Models;
using TrainingRequestAPI.Services;

namespace TrainingRequestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingController : ControllerBase
{
    private readonly PowerAutomateService _powerAutomate;
    private readonly ILogger<TrainingController> _logger;

    public TrainingController(
        PowerAutomateService powerAutomate,
        ILogger<TrainingController> logger)
    {
        _powerAutomate = powerAutomate;
        _logger = logger;
    }

    /// <summary>
    /// Envía una nueva solicitud de formación
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TrainingResponse), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] TrainingRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Course))
        {
            return BadRequest(new { Error = "Name, Email y Course son obligatorios." });
        }

        var requestId = $"TRN-{DateTime.UtcNow:yyyy}-{Guid.NewGuid().ToString()[..6].ToUpper()}";

        _logger.LogInformation("Nueva solicitud: {Id} de {Name}", requestId, request.Name);

        var triggered = await _powerAutomate.TriggerFlowAsync(request, requestId);

        if (!triggered)
            _logger.LogWarning("Power Automate no configurado o no disponible para {Id}", requestId);

        return Ok(new TrainingResponse
        {
            RequestId = requestId,
            Message = "Solicitud recibida correctamente. Recibirás un email de confirmación.",
            Status = triggered ? "Procesada" : "Registrada",
            CreatedAt = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Comprueba que la API está activa
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health() => Ok(new { Status = "OK", Timestamp = DateTime.UtcNow });
}
