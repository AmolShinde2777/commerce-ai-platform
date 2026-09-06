using System.Text.Json;
using System.Text.Json.Serialization;
using CommerceAI.Application.Products.Queries.GetProductById;
using CommerceAI.Application.Products.Queries.GetProducts;
using CommerceAI.Application.Products.Queries.SearchProducts;

namespace CommerceAI.AI.Tools;

public sealed class ProductToolExecutor
{
    private readonly GetProductsHandler _getProductsHandler;
    private readonly GetProductByIdHandler _getProductByIdHandler;

    private readonly SearchProductsHandler _searchProductsHandler;

    public ProductToolExecutor(
    GetProductsHandler getProductsHandler,
    GetProductByIdHandler getProductByIdHandler,
    SearchProductsHandler searchProductsHandler)
{
    _getProductsHandler = getProductsHandler;
    _getProductByIdHandler = getProductByIdHandler;
    _searchProductsHandler = searchProductsHandler;
}

    public async Task<string> ExecuteAsync(
        string functionName,
        BinaryData functionArguments,
        CancellationToken cancellationToken = default)
    {
        return functionName switch
        {
            "get_products" =>
                await ExecuteGetProductsAsync(cancellationToken),

            "get_product" =>
                await ExecuteGetProductAsync(
                    functionArguments,
                    cancellationToken),

            "search_products" =>
                await ExecuteSearchProductsAsync(
                    functionArguments,
                    cancellationToken),

            _ => throw new InvalidOperationException(
                $"Unknown AI function: {functionName}")
        };
    }

    private async Task<string> ExecuteGetProductsAsync(
        CancellationToken cancellationToken)
    {
        var products = await _getProductsHandler.HandleAsync(
            new GetProductsQuery(),
            cancellationToken);

        return JsonSerializer.Serialize(products);
    }

    private async Task<string> ExecuteGetProductAsync(
        BinaryData functionArguments,
        CancellationToken cancellationToken)
    {
        var arguments = JsonSerializer.Deserialize<GetProductArguments>(
            functionArguments.ToString());

        if (arguments is null)
        {
            throw new InvalidOperationException(
                "Invalid arguments for get_product.");
        }

        if (string.IsNullOrWhiteSpace(arguments.Id))
        {
            throw new InvalidOperationException(
                "The product ID is required.");
        }

        if (!Guid.TryParse(arguments.Id, out var productId))
        {
            throw new InvalidOperationException(
                "The product ID must be a valid GUID.");
        }

        var product = await _getProductByIdHandler.HandleAsync(
            new GetProductByIdQuery(productId),
            cancellationToken);

        return JsonSerializer.Serialize(product);
    }

    private async Task<string> ExecuteSearchProductsAsync(
        BinaryData functionArguments,
        CancellationToken cancellationToken)
    {
        var arguments = JsonSerializer.Deserialize<SearchProductsArguments>(
            functionArguments.ToString());

        if (arguments is null)
        {
            throw new InvalidOperationException(
                "Invalid arguments for search_products.");
        }

        if (string.IsNullOrWhiteSpace(arguments.Query))
        {
            throw new InvalidOperationException(
                "The search query is required.");
        }

        var products = await _searchProductsHandler.HandleAsync(
            new SearchProductsQuery(arguments.Query),
            cancellationToken);

        return JsonSerializer.Serialize(products);
    }

    private sealed record SearchProductsArguments(
    [property: JsonPropertyName("query")] string Query);

    private sealed record GetProductArguments(
    [property: JsonPropertyName("id")] string Id);
}