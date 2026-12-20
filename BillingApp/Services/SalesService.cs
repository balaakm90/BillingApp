using BillingApp.Models;

namespace BillingApp.Services;

public class SalesService
{
    public decimal CalculateTotal(decimal quantity, decimal unitPrice, decimal gst)
    {
        decimal subtotal = quantity * unitPrice;
        decimal gstAmount = subtotal * gst / 100;

        return Math.Round(subtotal + gstAmount, 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalculateGrandTotal(IEnumerable<SalesItem> items) =>
        items.Sum(item => item.Total);

    public string? ValidateStock(IEnumerable<SalesItem> salesItems, IEnumerable<PurchaseItem> purchasedItems)
    {
        foreach (IGrouping<string, SalesItem> saleGroup in salesItems.GroupBy(
                     item => item.ProductName,
                     StringComparer.OrdinalIgnoreCase))
        {
            decimal requested = saleGroup.Sum(item => item.Quantity);
            decimal available = purchasedItems
                .Where(item => string.Equals(item.ProductName, saleGroup.Key, StringComparison.OrdinalIgnoreCase))
                .Sum(item => item.AvailableQuantity ?? item.Quantity);

            if (requested > available)
                return $"Insufficient stock for {saleGroup.Key}. Requested: {requested:N2}; available: {available:N2}.";
        }

        return null;
    }

    public string? DeductStock(IEnumerable<SalesItem> salesItems, IList<PurchaseItem> purchasedItems)
    {
        SalesItem[] itemsToSell = salesItems.ToArray();
        string? validationError = ValidateStock(itemsToSell, purchasedItems);
        if (validationError != null)
            return validationError;

        foreach (IGrouping<string, SalesItem> saleGroup in itemsToSell.GroupBy(
                     item => item.ProductName,
                     StringComparer.OrdinalIgnoreCase))
        {
            decimal remaining = saleGroup.Sum(item => item.Quantity);
            foreach (PurchaseItem purchase in purchasedItems
                         .Where(item => string.Equals(item.ProductName, saleGroup.Key, StringComparison.OrdinalIgnoreCase))
                         .OrderBy(item => item.Id))
            {
                decimal available = purchase.AvailableQuantity ?? purchase.Quantity;
                decimal deduction = Math.Min(available, remaining);
                purchase.AvailableQuantity = available - deduction;
                remaining -= deduction;

                if (remaining == 0)
                    break;
            }
        }

        return null;
    }

    public string? ValidateItem(SalesItem item)
    {
        if (string.IsNullOrWhiteSpace(item.ProductName))
            return "Please enter a product name.";

        if (item.Quantity <= 0)
            return "Quantity must be greater than zero.";

        if (item.UnitPrice <= 0)
            return "Unit price must be greater than zero.";

        if (item.GST is < 0 or > 100)
            return "GST must be between 0 and 100.";

        return null;
    }
}
