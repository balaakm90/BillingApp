namespace BillingApp.Models;

public class SalesItem
{
    public int Id { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal GST { get; set; }

    public decimal Total { get; set; }
}
