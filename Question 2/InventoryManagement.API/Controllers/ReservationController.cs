using InventoryManagement.Business.Contracts;
using InventoryManagement.Business.DTOs;
using InventoryManagement.Business.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationService _service;

    public ReservationController(IReservationService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Reserve(
        [FromBody] ReservationRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return BadRequest("Idempotency key is required");
        }

        ReservationResult result = await _service.ReserveAsync(
            request.Sku,
            request.Quantity,
            idempotencyKey,
            ct);

        switch (result.Status)
        {
            case ReservationStatusEnum.Success:
                return StatusCode(201, result);

            case ReservationStatusEnum.InvalidRequest:
                return BadRequest(result);

            case ReservationStatusEnum.InsufficientStock:
                return Conflict(result);

            case ReservationStatusEnum.IdempotencyConflict:
                return Conflict(result);

            default:
                return StatusCode(500);
        }
    }
    }
}
