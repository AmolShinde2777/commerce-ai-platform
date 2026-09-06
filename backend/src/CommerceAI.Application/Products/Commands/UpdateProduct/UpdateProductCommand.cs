namespace CommerceAI.Application.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    string? Name = null,
    string? SKU = null,
    string? Description = null,
    decimal? Price = null,
    int? QuantityInStock = null,
    string? CategoryName = null,
    string? ImageUrl = null);