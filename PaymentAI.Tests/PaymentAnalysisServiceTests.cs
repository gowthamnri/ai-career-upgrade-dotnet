using Microsoft.Extensions.Logging.Abstractions;
using PaymentAI.Api.Interfaces;
using PaymentAI.Api.Models;
using PaymentAI.Api.Services;
using Xunit;

namespace PaymentAI.Tests;

public class PaymentAnalysisServiceTests
{
    [Theory]
    [InlineData("Failed", 50000, "INR", "High")]
    [InlineData("Failed", 49999, "INR", "Medium")]
    [InlineData("Pending", 1500, "INR", "Medium")]
    [InlineData("Success", 1500, "INR", "Low")]
    [InlineData("Refunded", 1500, "INR", "Low")]
    [InlineData("Failed", 60000, "USD", "NotEvaluated")]
    [InlineData("failed", 50000, "inr", "High")]
    public async Task AnalyzeAsync_ReturnsExpectedRiskLevel(
        string status,
        int amount,
        string currency,
        string expectedRisk)
    {
        // Arrange
        var aiService = new FakeAiService();

        var logger =
            NullLogger<PaymentAnalysisService>.Instance;

        var service =
            new PaymentAnalysisService(aiService, logger);

        var request = new PaymentRequest(
            TransactionId: "TXN1001",
            Amount: amount,
            Status: status,
            GatewayResponse: "Test response",
            Currency: currency
        );

        // Act
        var result = await service.AnalyzeAsync(
            request,
            CancellationToken.None);

        // Assert
        Assert.Equal(expectedRisk, result.RiskLevel);
    }

    private class FakeAiService : IAiService
    {
        public Task<string> AnalyzeAsync(
            PaymentRequest payment,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult("Test analysis");
        }
    }
}