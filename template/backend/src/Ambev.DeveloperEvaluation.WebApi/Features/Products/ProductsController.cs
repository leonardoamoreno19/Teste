using MediatR;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Ambev.DeveloperEvaluation.WebApi.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.GetProduct;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.UpdateProduct;
using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Application.Products.GetProduct;
using Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;
using Ambev.DeveloperEvaluation.Application.Products.DeleteProduct;
using Ambev.DeveloperEvaluation.Application.Products.ListProducts;
using Ambev.DeveloperEvaluation.Application.Products.GetCategories;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : BaseController
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public ProductsController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<CreateProductResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        var validator = new CreateProductRequestValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var command = _mapper.Map<CreateProductCommand>(request);
        var result = await _mediator.Send(command, cancellationToken);

        return Created(string.Empty, new ApiResponseWithData<CreateProductResponse>
        {
            Success = true,
            Message = "Product created successfully",
            Data = _mapper.Map<CreateProductResponse>(result)
        });
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponseWithData<GetProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProduct([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(new ApiResponseWithData<GetProductResponse>
        {
            Success = true,
            Message = "Product retrieved successfully",
            Data = _mapper.Map<GetProductResponse>(result)
        });
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponseWithData<UpdateProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProduct([FromRoute] Guid id, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var validator = new UpdateProductRequestValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var command = _mapper.Map<UpdateProductCommand>(request);
        command.Id = id;

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponseWithData<UpdateProductResponse>
        {
            Success = true,
            Message = "Product updated successfully",
            Data = _mapper.Map<UpdateProductResponse>(result)
        });
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProduct([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteProductCommand(id);
        await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse
        {
            Success = true,
            Message = "Product deleted successfully"
        });
    }

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<GetProductResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProducts(
        [FromQuery] int _page = 1,
        [FromQuery] int _size = 10,
        [FromQuery] string? _order = null,
        CancellationToken cancellationToken = default)
    {
        var query = await _mediator.Send(new ListProductsQuery(null), cancellationToken);

        query = ApplyOrdering(query, _order);

        var paginated = await PaginatedList<Domain.Entities.Product>.CreateAsync(query, _page, _size);
        var resultItems = _mapper.Map<List<GetProductResult>>(paginated.ToList());
        var responseItems = _mapper.Map<List<GetProductResponse>>(resultItems);

        return OkPaginated(new PaginatedList<GetProductResponse>(responseItems, paginated.TotalCount, _page, _size));
    }

    [HttpGet("categories")]
    [ProducesResponseType(typeof(ApiResponseWithData<IEnumerable<string>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategories(CancellationToken cancellationToken)
    {
        var categories = await _mediator.Send(new GetCategoriesQuery(), cancellationToken);

        return Ok(new ApiResponseWithData<IEnumerable<string>>
        {
            Success = true,
            Message = "Categories retrieved successfully",
            Data = categories
        });
    }

    [HttpGet("category/{category}")]
    [ProducesResponseType(typeof(PaginatedResponse<GetProductResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProductsByCategory(
        [FromRoute] string category,
        [FromQuery] int _page = 1,
        [FromQuery] int _size = 10,
        [FromQuery] string? _order = null,
        CancellationToken cancellationToken = default)
    {
        var query = await _mediator.Send(new ListProductsQuery(category), cancellationToken);

        query = ApplyOrdering(query, _order);

        var paginated = await PaginatedList<Domain.Entities.Product>.CreateAsync(query, _page, _size);
        var resultItems = _mapper.Map<List<GetProductResult>>(paginated.ToList());
        var responseItems = _mapper.Map<List<GetProductResponse>>(resultItems);

        return OkPaginated(new PaginatedList<GetProductResponse>(responseItems, paginated.TotalCount, _page, _size));
    }

    private static IQueryable<Domain.Entities.Product> ApplyOrdering(IQueryable<Domain.Entities.Product> query, string? order)
    {
        if (string.IsNullOrWhiteSpace(order))
            return query;

        var parts = order.Trim('"').Split(',', StringSplitOptions.RemoveEmptyEntries);
        IOrderedQueryable<Domain.Entities.Product>? ordered = null;

        foreach (var part in parts)
        {
            var tokens = part.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var field = tokens[0].ToLowerInvariant();
            var desc = tokens.Length > 1 && tokens[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

            if (ordered == null)
            {
                ordered = field switch
                {
                    "title" => desc ? query.OrderByDescending(p => p.Title) : query.OrderBy(p => p.Title),
                    "price" => desc ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                    "category" => desc ? query.OrderByDescending(p => p.Category) : query.OrderBy(p => p.Category),
                    _ => query.OrderBy(p => p.Title)
                };
            }
            else
            {
                ordered = field switch
                {
                    "title" => desc ? ordered.ThenByDescending(p => p.Title) : ordered.ThenBy(p => p.Title),
                    "price" => desc ? ordered.ThenByDescending(p => p.Price) : ordered.ThenBy(p => p.Price),
                    "category" => desc ? ordered.ThenByDescending(p => p.Category) : ordered.ThenBy(p => p.Category),
                    _ => ordered.ThenBy(p => p.Title)
                };
            }
        }

        return ordered ?? query;
    }
}
