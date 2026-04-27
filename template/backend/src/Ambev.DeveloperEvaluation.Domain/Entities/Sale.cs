using Ambev.DeveloperEvaluation.Domain.Common;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class Sale : BaseEntity
{
    public Guid UserId { get; set; }
    public DateTime Date { get; set; }
    public string Branch { get; set; } = string.Empty;
    public bool IsCancelled { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<SaleItem> Items { get; set; } = new();

    public decimal TotalAmount => Items.Sum(i => i.TotalAmount);

    public Sale()
    {
        CreatedAt = DateTime.UtcNow;
    }

    public void AddItem(Guid productId, int quantity, decimal unitPrice)
    {
        if (quantity > 20)
            throw new DomainException("Cannot sell more than 20 units of the same product per sale.");

        decimal discount = quantity >= 10 ? 0.20m
                         : quantity >= 4  ? 0.10m
                         : 0.00m;

        Items.Add(new SaleItem
        {
            ProductId = productId,
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = discount,
            TotalAmount = unitPrice * quantity * (1 - discount)
        });
    }

    public void Cancel()
    {
        IsCancelled = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void CancelItem(Guid itemId)
    {
        var item = Items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new KeyNotFoundException($"Item with ID {itemId} not found in this sale.");

        item.IsCancelled = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
