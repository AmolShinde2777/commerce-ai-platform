using System.Text.Json;
using System.Text.Json.Serialization;
using CommerceAI.Application.Products.Queries.GetProductById;
using CommerceAI.Application.Products.Queries.GetProducts;
using CommerceAI.Application.Products.Queries.SearchProducts;
using CommerceAI.Application.Products.Commands.UpdateProduct;
using CommerceAI.Application.Products.Commands.ActivateProduct;
using CommerceAI.Application.Products.Commands.ArchiveProduct;

namespace CommerceAI.AI.Tools;

public sealed class ProductToolExecutor
{
    private readonly GetProductsHandler _getProductsHandler;
    private readonly GetProductByIdHandler _getProductByIdHandler;
    private readonly UpdateProductHandler _updateProductHandler;
    private readonly ActivateProductHandler _activateProductHandler;
    private readonly ArchiveProductHandler _archiveProductHandler;

    private readonly SearchProductsHandler _searchProductsHandler;

    public ProductToolExecutor(
    GetProductsHandler getProductsHandler,
    GetProductByIdHandler getProductByIdHandler,
    SearchProductsHandler searchProductsHandler,
    UpdateProductHandler updateProductHandler,
    ActivateProductHandler activateProductHandler,
    ArchiveProductHandler archiveProductHandler)
{
    _getProductsHandler = getProductsHandler;
    _getProductByIdHandler = getProductByIdHandler;
    _searchProductsHandler = searchProductsHandler;
    _updateProductHandler = updateProductHandler;
    _activateProductHandler = activateProductHandler;
    _archiveProductHandler = archiveProductHandler;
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

            "update_product" =>
                await ExecuteUpdateProductAsync(
                    functionArguments,
                    cancellationToken),

            "activate_product" =>
                await ExecuteActivateProductAsync(
                    functionArguments,
                    cancellationToken),

            "archive_product" =>
                await ExecuteArchiveProductAsync(
                    functionArguments,
                    cancellationToken),
            _ => throw new InvalidOperationException(
                $"Unknown AI function: {functionName}")
        };
    }

    private async Task<string> ExecuteUpdateProductAsync(
        BinaryData functionArguments,
        CancellationToken cancellationToken)
    {
        var arguments = JsonSerializer.Deserialize<UpdateProductArguments>(
            functionArguments.ToString());

        if (arguments is null)
        {
            throw new InvalidOperationException(
                "Invalid arguments for update_product.");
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

        var updated = await _updateProductHandler.HandleAsync(
            new UpdateProductCommand(
                productId,
                arguments.Name,
                arguments.Sku,
                arguments.Description,
                arguments.Price,
                arguments.QuantityInStock,
                arguments.CategoryName,
                arguments.ImageUrl),
            cancellationToken);

        if (!updated)
        {
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = "Product not found."
            });
        }

        return JsonSerializer.Serialize(new
        {
            success = true,
            productId
        });
    }

    private async Task<string> ExecuteActivateProductAsync(
        BinaryData functionArguments,
        CancellationToken cancellationToken)
    {
        var arguments = JsonSerializer.Deserialize<ActivateProductArguments>(
            functionArguments.ToString());

        if (arguments is null)
        {
            throw new InvalidOperationException(
                "Invalid arguments for activate_product.");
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

        var activated = await _activateProductHandler.HandleAsync(
            new ActivateProductCommand(productId),
            cancellationToken);

        if (!activated)
        {
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = "Product not found."
            });
        }

        return JsonSerializer.Serialize(new
        {
            success = true,
            productId,
            status = "Active"
        });
    }

    private async Task<string> ExecuteArchiveProductAsync(
        BinaryData functionArguments,
        CancellationToken cancellationToken)
    {
        var arguments = JsonSerializer.Deserialize<ArchiveProductArguments>(
            functionArguments.ToString());

        if (arguments is null)
        {
            throw new InvalidOperationException(
                "Invalid arguments for archive_product.");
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

        var archived = await _archiveProductHandler.HandleAsync(
            new ArchiveProductCommand(productId),
            cancellationToken);

        if (!archived)
        {
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = "Product not found."
            });
        }

        return JsonSerializer.Serialize(new
        {
            success = true,
            productId,
            status = "Archived"
        });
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

    private sealed record ActivateProductArguments(
    [property: JsonPropertyName("id")] string Id);

    private sealed record ArchiveProductArguments(
    [property: JsonPropertyName("id")] string Id);

    private sealed record GetProductArguments(
    [property: JsonPropertyName("id")] string Id);

    private sealed record UpdateProductArguments(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("sku")] string? Sku,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("price")] decimal? Price,
    [property: JsonPropertyName("quantityInStock")] int? QuantityInStock,
    [property: JsonPropertyName("categoryName")] string? CategoryName,
    [property: JsonPropertyName("imageUrl")] string? ImageUrl);
}