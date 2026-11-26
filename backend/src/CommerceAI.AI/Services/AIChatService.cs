using CommerceAI.AI.Clients;
using CommerceAI.AI.Tools;
using OpenAI.Responses;

namespace CommerceAI.AI.Services;

public sealed class AIChatService
{
    private const string Model = "gpt-5-mini";

    private readonly OpenAIClientFactory _clientFactory;
    private readonly ProductToolExecutor _productToolExecutor;

    public AIChatService(
        OpenAIClientFactory clientFactory,
        ProductToolExecutor productToolExecutor)
    {
        _clientFactory = clientFactory;
        _productToolExecutor = productToolExecutor;
    }

    public async Task<string> ChatAsync(
        string message,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException(
                "Message cannot be empty.",
                nameof(message));
        }

        var client = _clientFactory.Create();

        List<ResponseItem> inputItems =
        [
            ResponseItem.CreateSystemMessageItem(
                """
                You are Commerce AI, an AI assistant for managing and understanding
                an e-commerce product catalog.

                Rules:
                - Use the available product tools when you need information from the catalog.
                - Do not invent product information.
                - Only use information returned by the tools when answering questions
                about products.
                - Do not claim that you performed an action if no tool is available
                to perform that action.
                - If a user's request is unrelated to the product catalog and you
                don't have an appropriate tool, respond naturally and explain
                what you can help with.
                """),

            ResponseItem.CreateUserMessageItem(message)
        ];

        while (true)
        {
            var options = new CreateResponseOptions(Model, inputItems)
            {
                Tools =
                {
                    ProductToolDefinitions.GetProducts,
                    ProductToolDefinitions.GetProduct,
                    ProductToolDefinitions.SearchProducts,
                    ProductToolDefinitions.UpdateProduct,
                    ProductToolDefinitions.ActivateProduct,
                    ProductToolDefinitions.ArchiveProduct
                }
            };

            var result = await client.CreateResponseAsync(
                options,
                cancellationToken);

            var response = result.Value;

            inputItems.AddRange(response.OutputItems);

            var functionCallFound = false;

            foreach (var outputItem in response.OutputItems)
            {
                if (outputItem is not FunctionCallResponseItem functionCall)
                {
                    continue;
                }

                functionCallFound = true;

                var functionOutput =
                    await _productToolExecutor.ExecuteAsync(
                        functionCall.FunctionName,
                        functionCall.FunctionArguments,
                        cancellationToken);

                inputItems.Add(
                    new FunctionCallOutputResponseItem(
                        functionCall.CallId,
                        functionOutput));
            }

            if (!functionCallFound)
            {
                return response.GetOutputText();
            }
        }
    }
}