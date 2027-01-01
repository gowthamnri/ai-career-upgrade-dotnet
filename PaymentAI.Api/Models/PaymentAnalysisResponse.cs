namespace PaymentAI.Api.Models;

public record PaymentAnalysisResponse(
    string TransactionId,
    string Status,
    string Analysis,
    DateTimeOffset AnalyzedAt,
    string RiskLevel
);
