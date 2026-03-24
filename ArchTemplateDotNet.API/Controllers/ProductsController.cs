using ArchTemplateDotNet.Application.Products.Commands.CreateProduct;
using ArchTemplateDotNet.Application.Products.Commands.UpdateProductPrice;
using ArchTemplateDotNet.Application.Products.Queries.GetAllProducts;
using ArchTemplateDotNet.Application.Products.Queries.GetProductById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ArchTemplateDotNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllProductsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProductByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPatch("{id:guid}/price")]
    public async Task<IActionResult> UpdatePrice(
        Guid id,
        [FromBody] UpdatePriceRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductPriceCommand(id, request.NewPrice, request.Currency);
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }
}

public sealed record UpdatePriceRequest(decimal NewPrice, string Currency);
