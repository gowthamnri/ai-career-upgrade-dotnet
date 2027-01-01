using PaymentAI.Api.Interfaces;
using PaymentAI.Api.Models;

namespace PaymentAI.Api.Services;

public class MockAiService : IAiService
{
    public Task<string> AnalyzeAsync(
        PaymentRequest payment,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        string analysis = payment.Status
            .ToUpperInvariant() switch
        {
            "FAILED" =>
                $"Payment failed. Gateway response: " +
                $"{payment.GatewayResponse}. " +
                "Verify the transaction before retrying.",

            "SUCCESS" =>
                "Payment completed successfully. " +
                "Verify reconciliation status.",

            "PENDING" =>
                "Payment is awaiting confirmation. " +
                "Check the payment gateway status.",

            "REFUNDED" =>
                "Payment has been refunded. " +
                "Verify the refund reference and settlement status.",

            _ => "Unknown payment status. " +
                 "Manual investigation required."
        };

        return Task.FromResult(analysis);
    }
}