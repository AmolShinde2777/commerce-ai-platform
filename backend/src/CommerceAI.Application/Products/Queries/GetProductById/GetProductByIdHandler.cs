using CommerceAI.Domain.Interfaces;

namespace CommerceAI.Application.Products.Queries.GetProductById;

public sealed class GetProductByIdHandler
{
    private readonly IProductRepository _productRepository;

    public GetProductByIdHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto?> HandleAsync(
        GetProductByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(
            query.Id,
            cancellationToken);

        if (product is null)
        {
            return null;
        }

        return new ProductDto(
            product.Id,
            product.Name,
            product.SKU,
            product.Description,
            product.Price,
            product.QuantityInStock,
            product.CategoryName,
            product.ImageUrl,
            product.Status.ToString());
    }
}