using Api.Application.Features.Products.CreateProduct;
using Api.Application.Features.Products.GetProduct;
using Api.Application.Features.Products.GetProducts;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

public class ProductsController : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreateProductResponse>> Create(CreateProductCommand command)
    {
        var result = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetProductResponse>> GetById(Guid id)
    {
        var result = await Mediator.Send(new GetProductQuery(id));
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<List<GetProductsResponse>>> GetAll()
    {
        var result = await Mediator.Send(new GetProductsQuery());
        return Ok(result);
    }
}
