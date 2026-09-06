using CommerceAI.Application.Products.Commands.CreateProduct;
using CommerceAI.Application.Products.Queries;
using CommerceAI.Application.Products.Queries.GetProductById;
using CommerceAI.Application.Products.Commands.UpdateProduct;
using CommerceAI.Application.Products.Commands.DeleteProduct;
using CommerceAI.Application.Products.Queries.GetProducts;
using CommerceAI.Application.Products.Queries.SearchProducts;
using CommerceAI.Application.Products.Commands.ActivateProduct;
using CommerceAI.Application.Products.Commands.ArchiveProduct;
namespace CommerceAI.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
                       .WithTags("Products");

        group.MapPost("/", CreateProduct)
             .WithName("CreateProduct")
             .WithSummary("Creates a new product")
             .Produces<Guid>(StatusCodes.Status201Created)
             .ProducesValidationProblem();

        group.MapGet("/", GetProducts)
             .WithName("GetProducts")
             .WithSummary("Gets all products")
             .Produces<List<ProductDto>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", GetProductById)
             .WithName("GetProductById")
             .WithSummary("Gets a product by ID")
             .Produces<ProductDto>(StatusCodes.Status200OK)
             .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/search", SearchProducts)
             .WithName("SearchProducts")
             .WithSummary("Searches products by name, SKU, description, or category")
             .Produces<List<ProductDto>>(StatusCodes.Status200OK);

        group.MapPatch("/{id:guid}", UpdateProduct)
             .WithName("UpdateProduct")
             .WithSummary("Updates one or more product fields")
             .Produces(StatusCodes.Status204NoContent)
             .Produces(StatusCodes.Status404NotFound)
             .Produces(StatusCodes.Status400BadRequest);

        group.MapPost("/{id:guid}/activate", ActivateProduct)
            .WithName("ActivateProduct")
            .WithSummary("Activates a product")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/archive", ArchiveProduct)
            .WithName("ArchiveProduct")
            .WithSummary("Archives a product")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", DeleteProduct)
            .WithName("DeleteProduct")
            .WithSummary("Deletes a product")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> CreateProduct(
        CreateProductCommand command,
        CreateProductHandler handler,
        CancellationToken cancellationToken)
    {
        var productId = await handler.HandleAsync(command, cancellationToken);

        return Results.Created($"/api/products/{productId}", productId);
    }

    private static async Task<IResult> GetProducts(
        GetProductsHandler handler,
        CancellationToken cancellationToken)
    {
        var products = await handler.HandleAsync(
            new GetProductsQuery(),
            cancellationToken);

        return Results.Ok(products);
    }

    private static async Task<IResult> GetProductById(
        Guid id,
        GetProductByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var product = await handler.HandleAsync(
            new GetProductByIdQuery(id),
            cancellationToken);

        return product is null
            ? Results.NotFound()
            : Results.Ok(product);
    }

    private static async Task<IResult> SearchProducts(
        string q,
        SearchProductsHandler handler,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return Results.BadRequest(new
            {
                error = "Search query is required."
            });
        }

        var products = await handler.HandleAsync(
            new SearchProductsQuery(q),
            cancellationToken);

        return Results.Ok(products);
    }

    private static async Task<IResult> UpdateProduct(
    Guid id,
    UpdateProductCommand command,
    UpdateProductHandler handler,
    CancellationToken cancellationToken)
    {
        if (command.Name is null &&
            command.SKU is null &&
            command.Description is null &&
            command.Price is null &&
            command.QuantityInStock is null &&
            command.CategoryName is null &&
            command.ImageUrl is null)
        {
            return Results.BadRequest(new
            {
                error = "At least one product field must be provided."
            });
        }

        try
        {
            var updated = await handler.HandleAsync(
                command with { Id = id },
                cancellationToken);

            return updated
                ? Results.NoContent()
                : Results.NotFound();
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new
            {
                error = ex.Message
            });
        }
    }

    private static async Task<IResult> DeleteProduct(
        Guid id,
        DeleteProductHandler handler,
        CancellationToken cancellationToken)
    {
        var deleted = await handler.HandleAsync(
            new DeleteProductCommand(id),
            cancellationToken);

        return deleted
            ? Results.NoContent()
            : Results.NotFound();
    }

    private static async Task<IResult> ActivateProduct(
        Guid id,
        ActivateProductHandler handler,
        CancellationToken cancellationToken)
    {
        var activated = await handler.HandleAsync(
            new ActivateProductCommand(id),
            cancellationToken);

        return activated    
            ? Results.NoContent()
            : Results.NotFound();
    }

    private static async Task<IResult> ArchiveProduct(
        Guid id,
        ArchiveProductHandler handler,
    CancellationToken cancellationToken)
    {
        var archived = await handler.HandleAsync(
            new ArchiveProductCommand(id),
            cancellationToken);

        return archived
            ? Results.NoContent()
            : Results.NotFound();
    }
}