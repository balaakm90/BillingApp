using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using BillingApp.Models;
using BillingApp.Services;

namespace BillingApp.Forms.Purchases
{
    public partial class PurchaseForm : Form
    {
        private readonly PurchaseService purchaseService = new();

        private readonly BindingList<PurchaseItem> items = new();

        private int nextId = 1;
        private int? editingId;

        public PurchaseForm()
        {
            InitializeComponent();
            dgvItems.DataSource = items;

            numQuantity.ValueChanged += (_, _) => CalculateTotal();
            numPurchasePrice.ValueChanged += (_, _) => CalculateTotal();
            numGST.ValueChanged += (_, _) => CalculateTotal();
            btnAdd.Click += (_, _) => SaveItem();
            btnClear.Click += (_, _) => ClearProductFields();
            dgvItems.CellFormatting += DgvItems_CellFormatting;
            dgvItems.CellDoubleClick += DgvItems_CellDoubleClick;
            dgvItems.CellContentClick += DgvItems_CellContentClick;
            dgvItems.DataError += DgvItems_DataError;

            CalculateTotal();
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
            string columnName =
                e.ColumnIndex >= 0
                    ? dgvItems.Columns[e.ColumnIndex].Name
                    : "Unknown";

            System.Diagnostics.Debug.WriteLine(
                $"DataGridView Error in {columnName}: " +
                e.Exception?.Message);

            e.ThrowException = false;
        }

        private void CalculateTotal()
        {
            txtTotal.Text = purchaseService.CalculateTotal(numQuantity.Value, numPurchasePrice.Value, numGST.Value).ToString("N2");
        }

        private PurchaseItem CreateItem(int id)
        {
            return new PurchaseItem
            {
                Id = id,
                ProductName = txtProduct.Text.Trim(),
                Quantity = numQuantity.Value,
                PurchasePrice = numPurchasePrice.Value,
                SellingPrice = numSellingPrice.Value,
                MRP = numMRP.Value,
                GST = numGST.Value,
                Total = purchaseService.CalculateTotal(numQuantity.Value, numPurchasePrice.Value, numGST.Value)
            };
        }

        private void SaveItem()
        {
            PurchaseItem item = CreateItem(editingId ?? nextId);

            string? error = purchaseService.ValidateItem(item);

            if (error != null)
            {
                ShowWarning(error, "Validation");

                if (string.IsNullOrWhiteSpace(txtProduct.Text))
                    txtProduct.Focus();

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
            txtProduct.Focus();
        }

        private bool TryUpdateItem(PurchaseItem item)
        {
            if (editingId is not int id)
                return false;

            PurchaseItem? existing = items.FirstOrDefault(existingItem => existingItem.Id == id);
            if (existing == null)
                return false;

            items[items.IndexOf(existing)] = item;
            return true;
        }

        private void DgvItems_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvItems.Columns[e.ColumnIndex].Name
                == "Delete")
                return;

            if (dgvItems.Rows[e.RowIndex].DataBoundItem
                is not PurchaseItem item)
                return;

            editingId = item.Id;

            txtProduct.Text = item.ProductName;

            SetNumericValue(numQuantity, item.Quantity);
            SetNumericValue(numPurchasePrice, item.PurchasePrice);
            SetNumericValue(numSellingPrice, item.SellingPrice);
            SetNumericValue(numMRP, item.MRP);
            SetNumericValue(numGST, item.GST);

            CalculateTotal();

            SetEditMode(true);
            txtProduct.Focus();
        }

        private static void SetNumericValue(NumericUpDown control, decimal value)
        {
            control.Value = Math.Clamp(value, control.Minimum, control.Maximum);
        }

        private void DgvItems_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvItems.Columns[e.ColumnIndex].Name
                != "Delete")
                return;

            if (dgvItems.Rows[e.RowIndex].DataBoundItem
                is not PurchaseItem item)
                return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{item.ProductName}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            items.Remove(item);

            if (editingId == item.Id)
            {
                ClearProductFields();
            }

            UpdateGrandTotal();
            dgvItems.Refresh();
        }

        private void ClearProductFields()
        {
            editingId = null;

            txtProduct.Clear();

            numQuantity.Value = 1;
            numPurchasePrice.Value = 0;
            numSellingPrice.Value = 0;
            numMRP.Value = 0;
            numGST.Value = 0;

            SetEditMode(false);
            CalculateTotal();
        }

        private void UpdateGrandTotal()
        {
            lblGrandTotal.Text = $"Grand Total: ₹{purchaseService.CalculateGrandTotal(items):N2}";
        }

        private void SetEditMode(bool isEditing)
        {
            btnAdd.Text = isEditing ? "Update Item" : "Add Item";
        }

        private void ShowWarning(string message, string title)
        {
            MessageBox.Show(
                message,
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}