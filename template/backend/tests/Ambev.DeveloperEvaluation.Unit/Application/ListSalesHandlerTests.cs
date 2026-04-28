using Ambev.DeveloperEvaluation.Application.Sales.ListSales;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class ListSalesHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly ListSalesHandler _handler;

    public ListSalesHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _handler = new ListSalesHandler(_saleRepository);
    }

    [Fact(DisplayName = "Given existing sales When listing Then returns all sales")]
    public async Task Handle_WithSales_ReturnsAllSales()
    {
        // Given
        var sales = new List<Sale>
        {
            new() { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Branch = "Branch A" },
            new() { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Branch = "Branch B" }
        }.AsQueryable();

        _saleRepository.GetAll().Returns(sales);

        // When
        var result = await _handler.Handle(new ListSalesQuery(), CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        _saleRepository.Received(1).GetAll();
    }

    [Fact(DisplayName = "Given no sales When listing Then returns empty queryable")]
    public async Task Handle_NoSales_ReturnsEmptyQueryable()
    {
        // Given
        _saleRepository.GetAll().Returns(new List<Sale>().AsQueryable());

        // When
        var result = await _handler.Handle(new ListSalesQuery(), CancellationToken.None);

        // Then
        result.Should().BeEmpty();
        _saleRepository.Received(1).GetAll();
    }
}
