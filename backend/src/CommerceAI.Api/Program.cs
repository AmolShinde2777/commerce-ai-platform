using CommerceAI.Api.Endpoints;
using CommerceAI.Infrastructure;
using CommerceAI.AI.Clients;
using CommerceAI.AI.Tools;
using CommerceAI.AI.Services;
var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173",
                "https://commerce-ai-platform.vercel.app")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddSingleton<OpenAIClientFactory>();
builder.Services.AddScoped<ProductToolExecutor>();
builder.Services.AddScoped<AIChatService>();

var app = builder.Build();
app.UseCors("Frontend");

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

app.MapProductEndpoints();
app.MapChatEndpoints();

app.MapGet("/api/ai/test", async (OpenAIClientFactory clientFactory) =>
{
    var client = clientFactory.Create();

    var response = await client.CreateResponseAsync(
        "gpt-5-mini",
        "Say hello in one short sentence.");

    return Results.Ok(new
    {
        response = response.Value.GetOutputText()
    });
});

// Health endpoint
app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        Application = "CommerceAI API",
        Version = "v1",
        Status = "Running",
        Timestamp = DateTime.UtcNow
    });
})
.WithName("HealthCheck")
.WithSummary("Returns API health/status")
.WithTags("Health");

app.Run();