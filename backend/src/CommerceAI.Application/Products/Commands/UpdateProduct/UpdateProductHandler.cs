using CommerceAI.Domain.Interfaces;

namespace CommerceAI.Application.Products.Commands.UpdateProduct;

public sealed class UpdateProductHandler
{
    private readonly IProductRepository _productRepository;

    public UpdateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> HandleAsync(
        UpdateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (product is null)
        {
            return false;
        }

        if (command.Name is not null)
        {
            product.UpdateName(command.Name);
        }

        if (command.SKU is not null)
        {
            product.UpdateSku(command.SKU);
        }

        if (command.Description is not null)
        {
            product.UpdateDescription(command.Description);
        }

        if (command.Price.HasValue)
        {
            product.UpdatePrice(command.Price.Value);
        }

        if (command.QuantityInStock.HasValue)
        {
            product.UpdateQuantity(command.QuantityInStock.Value);
        }

        if (command.CategoryName is not null)
        {
            product.UpdateCategory(command.CategoryName);
        }

        if (command.ImageUrl is not null)
        {
            product.UpdateImage(command.ImageUrl);
        }

        await _productRepository.UpdateAsync(
            product,
            cancellationToken);

        return true;
    }
}