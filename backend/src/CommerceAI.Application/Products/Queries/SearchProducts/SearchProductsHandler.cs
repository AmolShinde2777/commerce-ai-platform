using CommerceAI.Domain.Interfaces;

namespace CommerceAI.Application.Products.Queries.SearchProducts;

public sealed class SearchProductsHandler
{
    private readonly IProductRepository _productRepository;

    public SearchProductsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IReadOnlyList<ProductDto>> HandleAsync(
        SearchProductsQuery query,
        CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.SearchAsync(
            query.SearchTerm,
            cancellationToken);

        return products
            .Select(product => new ProductDto(
                product.Id,
                product.Name,
                product.SKU,
                product.Description,
                product.Price,
                product.QuantityInStock,
                product.CategoryName,
                product.ImageUrl,
                product.Status.ToString()))
            .ToList();
    }
}