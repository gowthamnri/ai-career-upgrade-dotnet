using PaymentAI.Api.Interfaces;
using PaymentAI.Api.Models;

namespace PaymentAI.Api.Services;

public class PaymentAnalysisService(
    IAiService aiService,
    ILogger<PaymentAnalysisService> logger)
{
    public async Task<PaymentAnalysisResponse> AnalyzeAsync(
        PaymentRequest request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Analyzing transaction {TransactionId}",
            request.TransactionId);

        string analysis = await aiService.AnalyzeAsync(
            request,
            cancellationToken);

        string riskLevel = string.Equals(request.Currency, "INR", StringComparison.OrdinalIgnoreCase)
        ? (request.Status.ToUpperInvariant(), request.Amount) switch
        {
            ("FAILED", >= 50000m) => "High",
            ("FAILED", _) => "Medium",
            ("PENDING", _) => "Medium",
            ("SUCCESS", _) => "Low",
            ("REFUNDED", _) => "Low",
            _ => "Unknown"
        }
        : "NotEvaluated";

        return new PaymentAnalysisResponse(
            request.TransactionId,
            request.Status,
            analysis,
            DateTimeOffset.UtcNow,
            riskLevel
        );
    }
}