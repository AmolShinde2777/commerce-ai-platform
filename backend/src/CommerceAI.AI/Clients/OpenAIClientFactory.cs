using Microsoft.Extensions.Configuration;
using OpenAI.Responses;

namespace CommerceAI.AI.Clients;

public sealed class OpenAIClientFactory
{
    private readonly IConfiguration _configuration;

    public OpenAIClientFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public ResponsesClient Create()
    {
        var apiKey = _configuration["OPENAI_API_KEY"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "OPENAI_API_KEY is not configured.");
        }

        return new ResponsesClient(apiKey);
    }
}