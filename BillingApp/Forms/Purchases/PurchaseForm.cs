using System;
using System.ComponentModel;
using System.Drawing;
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

        // Purchase details
        private readonly TextBox txtPurchaseNo = new();
        private readonly DateTimePicker dtPurchase = new();
        private readonly TextBox txtSupplier = new();
        private readonly TextBox txtInvoiceNo = new();

        // Product details
        private readonly TextBox txtProduct = new();
        private readonly NumericUpDown numQuantity = new();
        private readonly NumericUpDown numPurchasePrice = new();
        private readonly NumericUpDown numSellingPrice = new();
        private readonly NumericUpDown numMRP = new();
        private readonly NumericUpDown numGST = new();
        private readonly TextBox txtTotal = new();

        // Buttons
        private readonly Button btnAdd = new();
        private readonly Button btnClear = new();

        // Grid
        private readonly DataGridView dgvItems = new();
        private readonly Label lblGrandTotal = new();

        private int nextId = 1;
        private int? editingId;

        private static readonly Font FieldFont = new("Segoe UI", 10);

        public PurchaseForm()
        {
            InitializeComponent();

            // Prevent overlap with designer-created controls.
            Controls.Clear();

            BuildForm();
        }

        private void BuildForm()
        {
            SuspendLayout();

            Text = "BillingApp - Purchase Entry";

            Size = new Size(1150, 780);
            MinimumSize = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;

            BackColor = Color.FromArgb(245, 247, 250);

            Font = FieldFont;

            // Main layout
            var main = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                ColumnCount = 1,
                RowCount = 5
            };

            main.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            main.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            main.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 145));

            main.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 240));

            main.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            main.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            Controls.Add(main);

            // =====================================
            // HEADER
            // =====================================

            var heading = new Label
            {
                Text = "PURCHASE ENTRY",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 65, 110),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            main.Controls.Add(heading, 0, 0);

            // =====================================
            // PURCHASE DETAILS
            // =====================================

            var purchaseGroup = CreateGroup("Purchase Details");

            main.Controls.Add(purchaseGroup, 0, 1);

            var purchaseLayout = CreateLayout(4, 2);

            purchaseGroup.Controls.Add(purchaseLayout);

            txtPurchaseNo.Text = "PUR-001";
            txtPurchaseNo.ReadOnly = true;

            AddField(
                purchaseLayout,
                "Purchase No",
                txtPurchaseNo,
                0,
                0);

            dtPurchase.Format = DateTimePickerFormat.Short;
            dtPurchase.Value = DateTime.Today;

            AddField(
                purchaseLayout,
                "Purchase Date",
                dtPurchase,
                2,
                0);

            AddField(
                purchaseLayout,
                "Supplier Name",
                txtSupplier,
                0,
                1);

            AddField(
                purchaseLayout,
                "Invoice No",
                txtInvoiceNo,
                2,
                1);

            // =====================================
            // PRODUCT ENTRY
            // =====================================

            var productGroup = CreateGroup("Product Entry");

            main.Controls.Add(productGroup, 0, 2);

            var productLayout = CreateLayout(6, 4);

            productGroup.Controls.Add(productLayout);

            AddField(
                productLayout,
                "Product Name",
                txtProduct,
                0,
                0);

            ConfigureNumeric(numQuantity, 1, 1000000, 0);
            numQuantity.Value = 1;

            AddField(
                productLayout,
                "Quantity",
                numQuantity,
                2,
                0);

            ConfigureNumeric(
                numPurchasePrice,
                0,
                100000000,
                2);

            AddField(
                productLayout,
                "Purchase Price",
                numPurchasePrice,
                4,
                0);

            ConfigureNumeric(
                numSellingPrice,
                0,
                100000000,
                2);

            AddField(
                productLayout,
                "Selling Price",
                numSellingPrice,
                0,
                1);

            ConfigureNumeric(
                numMRP,
                0,
                100000000,
                2);

            AddField(
                productLayout,
                "MRP",
                numMRP,
                2,
                1);

            ConfigureNumeric(
                numGST,
                0,
                100,
                2);

            AddField(
                productLayout,
                "GST %",
                numGST,
                4,
                1);

            txtTotal.ReadOnly = true;
            txtTotal.BackColor = Color.White;

            AddField(
                productLayout,
                "Total Amount",
                txtTotal,
                0,
                2);

            // Automatic calculation
            numQuantity.ValueChanged += (_, _) =>
                CalculateTotal();

            numPurchasePrice.ValueChanged += (_, _) =>
                CalculateTotal();

            numGST.ValueChanged += (_, _) =>
                CalculateTotal();

            // Buttons
            SetEditMode(false);
            btnClear.Text = "Clear";

            StyleButton(
                btnAdd,
                Color.FromArgb(35, 110, 190));

            StyleButton(
                btnClear,
                Color.FromArgb(100, 110, 125));

            productLayout.Controls.Add(btnAdd, 2, 3);
            productLayout.Controls.Add(btnClear, 4, 3);

            btnAdd.Click += (_, _) => SaveItem();

            btnClear.Click += (_, _) =>
                ClearProductFields();

            CalculateTotal();

            // =====================================
            // GRID
            // =====================================

            var gridGroup = CreateGroup("Added Purchase Items");

            main.Controls.Add(gridGroup, 0, 3);

            ConfigureGrid();

            gridGroup.Controls.Add(dgvItems);

            // =====================================
            // GRAND TOTAL
            // =====================================

            lblGrandTotal.Text = "Grand Total: ₹0.00";

            lblGrandTotal.Font =
                new Font("Segoe UI", 16, FontStyle.Bold);

            lblGrandTotal.ForeColor =
                Color.FromArgb(35, 65, 110);

            lblGrandTotal.TextAlign =
                ContentAlignment.MiddleRight;

            lblGrandTotal.Dock = DockStyle.Fill;

            main.Controls.Add(lblGrandTotal, 0, 4);

            ResumeLayout(true);
        }

        // =====================================
        // GROUP
        // =====================================

        private GroupBox CreateGroup(string title)
        {
            return new GroupBox
            {
                Text = title,
                Dock = DockStyle.Fill,
                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold),
                BackColor = Color.White,
                Padding = new Padding(10)
            };
        }

        // =====================================
        // LAYOUT
        // =====================================

        private TableLayoutPanel CreateLayout(
            int columns,
            int rows)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8),
                ColumnCount = columns,
                RowCount = rows
            };

            // Labels get less space than input controls.
            // Each label/control pair occupies equal total width.
            int pairs = columns / 2;

            float pairWidth = 100f / pairs;

            for (int i = 0; i < pairs; i++)
            {
                layout.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        pairWidth * 0.35f));

                layout.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        pairWidth * 0.65f));
            }

            for (int i = 0; i < rows; i++)
            {
                layout.RowStyles.Add(
                    new RowStyle(
                        SizeType.Percent,
                        100f / rows));
            }

            return layout;
        }

        // =====================================
        // ADD FIELD
        // =====================================

        private void AddField(
            TableLayoutPanel layout,
            string label,
            Control control,
            int column,
            int row)
        {
            var lbl = new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9),
                AutoEllipsis = true
            };

            control.Dock = DockStyle.Fill;
            control.Font = new Font("Segoe UI", 10);
            control.Margin = new Padding(3, 6, 10, 6);

            layout.Controls.Add(lbl, column, row);
            layout.Controls.Add(control, column + 1, row);
        }

        // =====================================
        // NUMERIC CONFIGURATION
        // =====================================

        private void ConfigureNumeric(
            NumericUpDown control,
            decimal minimum,
            decimal maximum,
            int decimalPlaces)
        {
            control.Minimum = minimum;
            control.Maximum = maximum;
            control.DecimalPlaces = decimalPlaces;
            control.ThousandsSeparator = true;
            control.TextAlign = HorizontalAlignment.Right;
        }

        // =====================================
        // BUTTON STYLE
        // =====================================

        private void StyleButton(
            Button button,
            Color color)
        {
            button.Dock = DockStyle.Fill;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.Font = new Font(
                "Segoe UI",
                10,
                FontStyle.Bold);
        }

        // =====================================
        // GRID CONFIGURATION
        // =====================================

        private void ConfigureGrid()
        {
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.AutoGenerateColumns = false;

            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;

            dgvItems.ReadOnly = true;

            dgvItems.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvItems.MultiSelect = false;
            dgvItems.RowHeadersVisible = false;

            dgvItems.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvItems.BackgroundColor = Color.White;
            dgvItems.BorderStyle = BorderStyle.None;

            dgvItems.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvItems.EnableHeadersVisualStyles = false;

            dgvItems.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 65, 110);

            dgvItems.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvItems.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvItems.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvItems.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 235, 250);

            dgvItems.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvItems.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 252);

            dgvItems.ColumnHeadersHeight = 38;
            dgvItems.RowTemplate.Height = 40;

            dgvItems.Columns.Clear();

            // Serial number
            dgvItems.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "SerialNo",
                    HeaderText = "S.No",

                    ValueType = typeof(string),

                    Width = 60,
                    MinimumWidth = 60,

                    AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.None,

                    SortMode =
                        DataGridViewColumnSortMode.NotSortable
                });

            // Product columns
            AddColumn("ProductName", "Product");
            AddColumn("Quantity", "Qty");
            AddColumn("PurchasePrice", "Purchase Price");
            AddColumn("SellingPrice", "Selling Price");
            AddColumn("MRP", "MRP");
            AddColumn("GST", "GST %");
            AddColumn("Total", "Total");

            // Delete button column
            dgvItems.Columns.Add(
                new DataGridViewButtonColumn
                {
                    Name = "Delete",
                    HeaderText = "",
                    Text = "X",

                    UseColumnTextForButtonValue = true,

                    Width = 55,
                    MinimumWidth = 55,

                    AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.None,

                    FlatStyle = FlatStyle.Flat,

                    SortMode =
                        DataGridViewColumnSortMode.NotSortable,

                    DefaultCellStyle =
                        new DataGridViewCellStyle
                        {
                            ForeColor = Color.Firebrick,

                            Alignment =
                                DataGridViewContentAlignment.MiddleCenter,

                            Font = new Font(
                                "Segoe UI",
                                11,
                                FontStyle.Bold)
                        }
                });

            dgvItems.DataSource = items;

            // Only one CellFormatting handler.
            dgvItems.CellFormatting +=
                DgvItems_CellFormatting;

            dgvItems.CellDoubleClick +=
                DgvItems_CellDoubleClick;

            dgvItems.CellContentClick +=
                DgvItems_CellContentClick;

            dgvItems.DataError +=
                DgvItems_DataError;
        }

        // =====================================
        // GRID COLUMN
        // =====================================

        private void AddColumn(
            string property,
            string header)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = property,
                DataPropertyName = property,
                HeaderText = header,

                SortMode =
                    DataGridViewColumnSortMode.NotSortable
            };

            if (property == "ProductName")
            {
                column.FillWeight = 180;
            }

            if (property == "Quantity")
            {
                column.FillWeight = 65;
            }

            if (property == "PurchasePrice" ||
                property == "SellingPrice" ||
                property == "MRP" ||
                property == "Total")
            {
                column.DefaultCellStyle.Format = "N2";

                column.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            if (property == "GST")
            {
                column.DefaultCellStyle.Format = "N2";
            }

            dgvItems.Columns.Add(column);
        }

        // =====================================
        // SERIAL NUMBER FORMATTING
        // =====================================

        private void DgvItems_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvItems.Columns[e.ColumnIndex].Name
                == "SerialNo")
            {
                e.Value = (e.RowIndex + 1).ToString();

                e.FormattingApplied = true;
            }
        }

        // =====================================
        // DATA ERROR
        // =====================================

        private void DgvItems_DataError(
            object? sender,
            DataGridViewDataErrorEventArgs e)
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

        // =====================================
        // CALCULATE TOTAL
        // =====================================

        private void CalculateTotal()
        {
            decimal total =
                purchaseService.CalculateTotal(
                    numQuantity.Value,
                    numPurchasePrice.Value,
                    numGST.Value);

            txtTotal.Text = total.ToString("N2");
        }

        // =====================================
        // CREATE ITEM
        // =====================================

        private PurchaseItem CreateItem(int id)
        {
            var item = new PurchaseItem
            {
                Id = id,
                ProductName = txtProduct.Text.Trim(),
                Quantity = numQuantity.Value,
                PurchasePrice = numPurchasePrice.Value,
                SellingPrice = numSellingPrice.Value,
                MRP = numMRP.Value,
                GST = numGST.Value
            };

            item.Total =
                purchaseService.CalculateTotal(
                    item.Quantity,
                    item.PurchasePrice,
                    item.GST);

            return item;
        }

        // =====================================
        // SAVE ITEM
        // =====================================

        private void SaveItem()
        {
            PurchaseItem item = CreateItem(editingId ?? nextId);

            string? error = purchaseService.ValidateItem(item);

            if (error != null)
            {
                ShowValidationWarning(error);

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
            RefreshGrid();
            ClearProductFields();
            txtProduct.Focus();
        }

        private bool TryUpdateItem(PurchaseItem item)
        {
            if (!editingId.HasValue)
                return false;

            PurchaseItem? existing = items.FirstOrDefault(
                x => x.Id == editingId.Value);

            if (existing == null)
                return false;

            int index = items.IndexOf(existing);

            if (index < 0)
                return false;

            items[index] = item;
            return true;
        }

        // =====================================
        // EDIT ITEM
        // =====================================

        private void DgvItems_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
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

        // =====================================
        // SAFE NUMERIC VALUE
        // =====================================

        private void SetNumericValue(
            NumericUpDown control,
            decimal value)
        {
            control.Value = Math.Min(
                control.Maximum,
                Math.Max(control.Minimum, value));
        }

        // =====================================
        // DELETE ITEM
        // =====================================

        private void DgvItems_CellContentClick(
            object? sender,
            DataGridViewCellEventArgs e)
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

            RefreshGrid();
        }

        // =====================================
        // CLEAR FIELDS
        // =====================================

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

        // =====================================
        // GRAND TOTAL
        // =====================================

        private void UpdateGrandTotal()
        {
            decimal grandTotal =
                purchaseService.CalculateGrandTotal(items);

            lblGrandTotal.Text =
                $"Grand Total: ₹{grandTotal:N2}";
        }

        private void SetEditMode(bool isEditing)
        {
            btnAdd.Text = isEditing ? "Update Item" : "Add Item";
        }

        private void RefreshGrid()
        {
            dgvItems.Refresh();
        }

        private void ShowValidationWarning(string message)
        {
            ShowWarning(message, "Validation");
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