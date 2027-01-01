using PaymentAI.Api.Models;

namespace PaymentAI.Api.Interfaces;

public interface IAiService
{
    Task<string> AnalyzeAsync(
        PaymentRequest payment,
        CancellationToken cancellationToken);
}