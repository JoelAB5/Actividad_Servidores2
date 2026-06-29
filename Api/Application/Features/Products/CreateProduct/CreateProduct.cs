using Api.Application.Common.Interfaces;
using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Products.CreateProduct;

// 1. Command
public record CreateProductCommand(
    string Name,
    string Description,
    decimal PriceAmount,
    string PriceCurrency,
    string Sku) : IRequest<CreateProductResponse>;

// 2. Response DTO
public record CreateProductResponse(
    Guid Id,
    string Name,
    string Description,
    decimal PriceAmount,
    string PriceCurrency,
    string Sku);

// 3. Validator (FluentValidation)
public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido.")
            .MaximumLength(100).WithMessage("El nombre no debe exceder 100 caracteres.");

        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("El SKU es requerido.")
            .MaximumLength(20).WithMessage("El SKU no debe exceder 20 caracteres.");

        RuleFor(x => x.PriceAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El precio debe ser igual o mayor a cero.");

        RuleFor(x => x.PriceCurrency)
            .NotEmpty().WithMessage("La moneda es requerida.")
            .Length(3).WithMessage("La moneda debe tener exactamente 3 caracteres (ej. USD, MXN).");
    }
}

// 4. Handler
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, CreateProductResponse>
{
    private readonly IApplicationDbContext _context;

    public CreateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CreateProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Regla de negocio en la aplicación: Validar SKU único
        var skuExists = await _context.Products
            .AnyAsync(p => p.Sku == request.Sku.ToUpperInvariant(), cancellationToken);

        if (skuExists)
        {
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure("Sku", $"El SKU '{request.Sku}' ya está registrado.")
            });
        }

        // Crear la entidad utilizando los objetos de valor y reglas de dominio
        var price = new Money(request.PriceAmount, request.PriceCurrency);
        var product = new Product(request.Name, request.Description, price, request.Sku);

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        // Mapear al DTO de respuesta de la característica
        return new CreateProductResponse(
            product.Id,
            product.Name,
            product.Description,
            product.Price.Amount,
            product.Price.Currency,
            product.Sku);
    }
}
