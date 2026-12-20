using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using BillingApp.Forms.Purchases;
using BillingApp.Models;
using BillingApp.Services;

namespace BillingApp.Forms.Sales;

public partial class SalesForm : Form
{
    private readonly SalesService salesService = new();
    private readonly PurchaseItemStore purchaseItemStore = new();
    private readonly BindingList<SalesItem> items = new();
    private List<PurchaseItem> allPurchasedItems = [];
    private PurchaseItem[] purchasedProducts = [];
    private int nextId = 1;
    private int? editingId;

    public SalesForm()
    {
        InitializeComponent();
        dgvItems.DataSource = items;

        cbProduct.SelectedIndexChanged += (_, _) => UpdateSelectedProduct();
        cbProduct.TextChanged += (_, _) => UpdateSelectedProduct();
        numQuantity.ValueChanged += (_, _) => CalculateTotal();
        numGST.ValueChanged += (_, _) => CalculateTotal();
        btnAdd.Click += (_, _) => SaveItem();
        btnClear.Click += (_, _) => ClearProductFields();
        btnSubmit.Click += (_, _) => SubmitSale();
        btnPurchases.Click += (_, _) => OpenPurchases();
        dgvItems.CellFormatting += DgvItems_CellFormatting;
        dgvItems.CellDoubleClick += DgvItems_CellDoubleClick;
        dgvItems.CellContentClick += DgvItems_CellContentClick;
        dgvItems.DataError += DgvItems_DataError;

        LoadPurchasedProducts();
        CalculateTotal();
    }

    private void CalculateTotal()
    {
        PurchaseItem? product = FindSelectedProduct();
        decimal unitPrice = product?.SellingPrice ?? 0;
        txtTotal.Text = salesService.CalculateTotal(numQuantity.Value, unitPrice, numGST.Value).ToString("N2");
    }

    private SalesItem CreateItem(int id)
    {
        PurchaseItem? product = FindSelectedProduct();
        decimal unitPrice = product?.SellingPrice ?? 0;

        return new SalesItem
        {
            Id = id,
            ProductName = product?.ProductName ?? cbProduct.Text.Trim(),
            Quantity = numQuantity.Value,
            UnitPrice = unitPrice,
            GST = numGST.Value,
            Total = salesService.CalculateTotal(numQuantity.Value, unitPrice, numGST.Value)
        };
    }

    private void SaveItem()
    {
        if (FindSelectedProduct() == null)
        {
            ShowWarning("Select a product from the purchased items list before adding it to a sale.", "Product Required");
            cbProduct.Focus();
            return;
        }

        SalesItem item = CreateItem(editingId ?? nextId);
        string? error = salesService.ValidateItem(item);

        if (error != null)
        {
            ShowWarning(error, "Validation");
            if (cbProduct.SelectedIndex < 0)
                cbProduct.Focus();
            return;
        }

        string? stockError = salesService.ValidateStock(
            items.Where(existingItem => existingItem.Id != item.Id).Append(item),
            allPurchasedItems);
        if (stockError != null)
        {
            ShowWarning(stockError, "Insufficient Stock");
            return;
        }

        if (editingId.HasValue)
        {
            if (!TryUpdateItem(item))
            {
                ShowWarning("Selected item was not found.", "Update Failed");
                ClearProductFields();
                return;
            }
        }
        else
        {
            items.Add(item);
            nextId++;
        }

        UpdateGrandTotal();
        dgvItems.Refresh();
        ClearProductFields();
        cbProduct.Focus();
    }

    private bool TryUpdateItem(SalesItem item)
    {
        if (editingId is not int id)
            return false;

        SalesItem? existing = items.FirstOrDefault(existingItem => existingItem.Id == id);
        if (existing == null)
            return false;

        items[items.IndexOf(existing)] = item;
        return true;
    }

    private void DgvItems_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvItems.Columns[e.ColumnIndex].Name != "SerialNo")
            return;

        e.Value = (e.RowIndex + 1).ToString();
        e.FormattingApplied = true;
    }

    private void DgvItems_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        string columnName = e.ColumnIndex >= 0 ? dgvItems.Columns[e.ColumnIndex].Name : "Unknown";
        System.Diagnostics.Debug.WriteLine($"DataGridView Error in {columnName}: {e.Exception?.Message}");
        e.ThrowException = false;
    }

    private void DgvItems_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvItems.Columns[e.ColumnIndex].Name == "Delete")
            return;

        if (dgvItems.Rows[e.RowIndex].DataBoundItem is not SalesItem item)
            return;

        PurchaseItem? purchasedProduct = purchasedProducts
            .FirstOrDefault(product => string.Equals(product.ProductName, item.ProductName, StringComparison.OrdinalIgnoreCase));

        if (purchasedProduct == null)
        {
            ShowWarning("This product is no longer in the purchased items list.", "Product Unavailable");
            return;
        }

        editingId = item.Id;
        cbProduct.SelectedItem = purchasedProduct;
        SetNumericValue(numQuantity, item.Quantity);
        SetNumericValue(numGST, item.GST);
        CalculateTotal();
        SetEditMode(true);
        cbProduct.Focus();
    }

    private void DgvItems_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvItems.Columns[e.ColumnIndex].Name != "Delete")
            return;

        if (dgvItems.Rows[e.RowIndex].DataBoundItem is not SalesItem item)
            return;

        DialogResult result = MessageBox.Show(
            $"Are you sure you want to delete '{item.ProductName}'?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        items.Remove(item);
        if (editingId == item.Id)
            ClearProductFields();

        UpdateGrandTotal();
        dgvItems.Refresh();
    }

    private static void SetNumericValue(NumericUpDown control, decimal value)
    {
        control.Value = Math.Clamp(value, control.Minimum, control.Maximum);
    }

    private void ClearProductFields()
    {
        editingId = null;
        cbProduct.SelectedIndex = -1;
        cbProduct.Text = string.Empty;
        numQuantity.Value = 1;
        numGST.Value = 0;
        SetEditMode(false);
        CalculateTotal();
    }

    private void SetEditMode(bool isEditing)
    {
        btnAdd.Text = isEditing ? "Update Item" : "Add Item";
    }

    private void UpdateGrandTotal()
    {
        lblGrandTotal.Text = $"Grand Total: ₹{salesService.CalculateGrandTotal(items):N2}";
    }

    private void OpenPurchases()
    {
        using PurchaseForm purchaseForm = new();
        purchaseForm.ShowDialog(this);
        LoadPurchasedProducts();
    }

    private void LoadPurchasedProducts()
    {
        try
        {
            allPurchasedItems = purchaseItemStore.LoadItems();
            purchasedProducts = allPurchasedItems
                .Where(item => (item.AvailableQuantity ?? item.Quantity) > 0)
                .GroupBy(item => item.ProductName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(group => group.Last())
                .OrderBy(item => item.ProductName, StringComparer.CurrentCultureIgnoreCase)
                .ToArray();

            cbProduct.DataSource = purchasedProducts;
            cbProduct.DisplayMember = nameof(PurchaseItem.ProductName);
            cbProduct.SelectedIndex = -1;
            cbProduct.Text = string.Empty;
            btnAdd.Enabled = true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            allPurchasedItems = [];
            purchasedProducts = [];
            cbProduct.DataSource = null;
            btnAdd.Enabled = false;
            ShowStorageError(exception);
        }
    }

    private PurchaseItem? FindSelectedProduct() =>
        purchasedProducts.FirstOrDefault(product =>
            string.Equals(product.ProductName, cbProduct.Text.Trim(), StringComparison.OrdinalIgnoreCase));

    private void UpdateSelectedProduct()
    {
        PurchaseItem? product = FindSelectedProduct();
        if (product == null)
        {
            lblStockOnHand.Text = "On hand: -";
        }
        else
        {
            SetNumericValue(numGST, product.GST);
            decimal available = allPurchasedItems
                .Where(item => string.Equals(item.ProductName, product.ProductName, StringComparison.OrdinalIgnoreCase))
                .Sum(item => item.AvailableQuantity ?? item.Quantity);
            lblStockOnHand.Text = $"On hand: {available:N2}";
        }

        CalculateTotal();
    }

    private void SubmitSale()
    {
        if (items.Count == 0)
        {
            ShowWarning("Add at least one item before submitting the sale.", "Empty Sale");
            return;
        }

        DialogResult confirmation = MessageBox.Show(
            "Submit this sale and deduct the quantities from on-hand stock?",
            "Confirm Sale",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (confirmation != DialogResult.Yes)
            return;

        try
        {
            List<PurchaseItem> inventory = purchaseItemStore.LoadItems();
            string? stockError = salesService.DeductStock(items.ToList(), inventory);
            if (stockError != null)
            {
                ShowWarning(stockError, "Insufficient Stock");
                LoadPurchasedProducts();
                return;
            }

            purchaseItemStore.SaveItems(inventory);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            ShowStorageError(exception);
            return;
        }

        decimal submittedTotal = salesService.CalculateGrandTotal(items);
        items.Clear();
        ClearProductFields();
        UpdateGrandTotal();
        LoadPurchasedProducts();

        MessageBox.Show(
            $"Sale submitted successfully. Total: ₹{submittedTotal:N2}",
            "Sale Submitted",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void ShowStorageError(Exception exception)
    {
        MessageBox.Show(
            $"Purchased items could not be read from:\n{purchaseItemStore.FilePath}\n\n{exception.Message}",
            "Purchase Storage Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private void ShowWarning(string message, string title)
    {
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
