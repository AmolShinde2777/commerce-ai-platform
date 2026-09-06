using CommerceAI.AI.Services;

namespace CommerceAI.Api.Endpoints;

public static class ChatEndpoints
{
    public static IEndpointRouteBuilder MapChatEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/chat")
            .WithTags("Chat");

        group.MapPost("/", Chat)
            .WithName("Chat")
            .WithSummary("Sends a message to the AI assistant")
            .Produces<ChatResponse>(200);

        return endpoints;
    }

    private static async Task<IResult> Chat(
        ChatRequest request,
        AIChatService chatService,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return Results.BadRequest(new
            {
                error = "Message is required."
            });
        }

        var response = await chatService.ChatAsync(
            request.Message,
            cancellationToken);

        return Results.Ok(new ChatResponse(response));
    }

    public sealed record ChatRequest(string Message);

    public sealed record ChatResponse(string Response);
}