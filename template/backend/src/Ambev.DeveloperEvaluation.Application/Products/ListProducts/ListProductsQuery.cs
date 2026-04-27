using Ambev.DeveloperEvaluation.Domain.Entities;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Products.ListProducts;

public record ListProductsQuery(string? Category) : IRequest<IQueryable<Product>>;
