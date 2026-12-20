namespace BillingApp.Models;

public class PurchaseItem
{
    public int Id { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal? AvailableQuantity { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal SellingPrice { get; set; }

    public decimal MRP { get; set; }

    public decimal GST { get; set; }

    public decimal Total { get; set; }
}
