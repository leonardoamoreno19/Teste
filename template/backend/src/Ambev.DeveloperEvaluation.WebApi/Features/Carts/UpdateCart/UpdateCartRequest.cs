namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart;

public class UpdateCartRequest
{
    public Guid UserId { get; set; }
    public DateTime Date { get; set; }
    public string Branch { get; set; } = string.Empty;
    public List<CartItemRequest> Products { get; set; } = new();
}
