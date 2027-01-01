using Microsoft.AspNetCore.Mvc;
using PaymentAI.Api.Models;
using PaymentAI.Api.Services;

namespace PaymentAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController(
    PaymentAnalysisService paymentService) : ControllerBase
{
    private static readonly string[] AllowedStatuses =
    [
        "Success",
        "Failed",
        "Pending",
        "Refunded"
    ];

    private static readonly string[] AllowedCurrencies =
    [
        "INR",
        "USD",
        "EUR"
    ];

    [HttpPost("analyze")]
    public async Task<ActionResult<PaymentAnalysisResponse>> AnalyzeAsync(
        [FromBody] PaymentRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.TransactionId))
        {
            return BadRequest(new
            {
                message = "Transaction ID is required"
            });
        }

        if (request.Amount <= 0)
        {
            return BadRequest(new
            {
                message = "Amount must be positive"
            });
        }

        if (!AllowedStatuses.Contains(
            request.Status,
            StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "Invalid payment status"
            });
        }

        if (!AllowedCurrencies.Contains(
            request.Currency,
            StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "Invalid currency"
            });
        }

        var response = await paymentService.AnalyzeAsync(
            request,
            cancellationToken);

        return Ok(response);
    }
}