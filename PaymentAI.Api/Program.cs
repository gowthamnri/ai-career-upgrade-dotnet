using PaymentAI.Api.Interfaces;
using PaymentAI.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Register application dependencies
builder.Services.AddScoped<IAiService, MockAiService>();
builder.Services.AddScoped<PaymentAnalysisService>();

// Register exception handling
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

// Simple application status endpoint
app.MapGet("/", () => "Payment AI API is running");

// Register controller endpoints
app.MapControllers();

app.Run();