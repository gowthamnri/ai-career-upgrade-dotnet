namespace PaymentAI.Api.Models;

public record PaymentRequest(
    string TransactionId,
    decimal Amount,
    string Status,
    string GatewayResponse,
    string Currency
);
