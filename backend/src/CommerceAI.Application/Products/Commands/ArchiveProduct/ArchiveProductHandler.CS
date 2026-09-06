using CommerceAI.Domain.Interfaces;

namespace CommerceAI.Application.Products.Commands.ArchiveProduct;

public sealed class ArchiveProductHandler
{
    private readonly IProductRepository _productRepository;

    public ArchiveProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> HandleAsync(
        ArchiveProductCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (product is null)
        {
            return false;
        }

        product.Archive();

        await _productRepository.UpdateAsync(
            product,
            cancellationToken);

        return true;
    }
}