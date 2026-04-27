namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts;

public class CartItemRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
