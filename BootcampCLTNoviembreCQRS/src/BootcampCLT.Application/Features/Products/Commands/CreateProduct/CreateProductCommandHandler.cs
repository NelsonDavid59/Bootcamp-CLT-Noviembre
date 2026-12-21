using BootcampCLT.Application.Common.CQRS;
using BootcampCLT.Application.Common.Interfaces;
using BootcampCLT.Application.Features.Products.DTOs;
using BootcampCLT.Application.Features.Products.Interfaces;
using BootcampCLT.Application.Features.Products.Mappings;
using BootcampCLT.Domain.Products;
using Microsoft.Extensions.Logging;

namespace BootcampCLT.Application.Features.Commands.CreateProduct;

public class CreateProductCommandHandler(
    IProductRepository productRepository, 
    IUnitOfWork unitOfWork,
    ILogger<CreateProductCommandHandler> logger) : ICommandHandler<CreateProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        // Creamos el producto
        var product = ProductEntity.Create(command.Name, command.Description, command.Price, command.MinStock);

        // Agregamos el producto con repository
        productRepository.Save(product);

        // Commit
        await unitOfWork.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Producto creado {ProductId} {ProductName} (stock {Stock}, precio {Price})",
            product.Id, product.Name, product.MinStock, product.Price);

        return product.ToResponse();
    }
}