using BillingApp.Models;

namespace BillingApp.Services
{
    public class PurchaseService
    {
        public decimal CalculateTotal(
            decimal quantity,
            decimal purchasePrice,
            decimal gst)
        {
            decimal subtotal = quantity * purchasePrice;

            decimal gstAmount = subtotal * gst / 100;

            return Math.Round(
                subtotal + gstAmount,
                2,
                MidpointRounding.AwayFromZero);
        }

        public decimal CalculateGrandTotal(
            IEnumerable<PurchaseItem> items)
        {
            return items.Sum(item => item.Total);
        }

        public string? ValidateItem(PurchaseItem item)
        {
            if (string.IsNullOrWhiteSpace(item.ProductName))
                return "Please enter a product name.";

            if (item.Quantity <= 0)
                return "Quantity must be greater than zero.";

            if (item.PurchasePrice <= 0)
                return "Purchase price must be greater than zero.";

            if (item.SellingPrice <= 0)
                return "Selling price must be greater than zero.";

            if (item.MRP <= 0)
                return "Please enter a valid MRP.";

            if (item.GST < 0 || item.GST > 100)
                return "GST must be between 0 and 100.";

            if (item.SellingPrice > item.MRP)
                return "Selling price cannot exceed MRP.";

            return null;
        }
    }
}