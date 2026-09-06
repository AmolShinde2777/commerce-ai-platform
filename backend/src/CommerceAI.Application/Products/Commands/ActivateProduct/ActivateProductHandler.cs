using CommerceAI.Domain.Interfaces;

namespace CommerceAI.Application.Products.Commands.ActivateProduct;

public sealed class ActivateProductHandler
{
    private readonly IProductRepository _productRepository;

    public ActivateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> HandleAsync(
        ActivateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (product is null)
        {
            return false;
        }

        product.Activate();

        await _productRepository.UpdateAsync(
            product,
            cancellationToken);

        return true;
    }
}