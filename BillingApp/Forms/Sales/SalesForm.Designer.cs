using System.ComponentModel;
using System.Drawing;

namespace BillingApp.Forms.Sales;

partial class SalesForm
{
    private IContainer components = null!;
    private TableLayoutPanel mainLayout = null!;
    private GroupBox invoiceGroup = null!;
    private GroupBox productGroup = null!;
    private GroupBox itemsGroup = null!;
    private TableLayoutPanel invoiceLayout = null!;
    private TableLayoutPanel productLayout = null!;
    private TableLayoutPanel footerLayout = null!;
    private Label heading = null!;
    private Label lblGrandTotal = null!;
    private Label lblInvoiceNo = null!;
    private Label lblInvoiceDate = null!;
    private Label lblCustomer = null!;
    private Label lblPhone = null!;
    private Label lblProduct = null!;
    private Label lblQuantity = null!;
    private Label lblGST = null!;
    private Label lblStockOnHand = null!;
    private Label lblTotal = null!;
    private TextBox txtInvoiceNo = null!;
    private DateTimePicker dtInvoice = null!;
    private TextBox txtCustomer = null!;
    private TextBox txtPhone = null!;
    private ComboBox cbProduct = null!;
    private NumericUpDown numQuantity = null!;
    private NumericUpDown numGST = null!;
    private TextBox txtTotal = null!;
    private Button btnPurchases = null!;
    private Button btnAdd = null!;
    private Button btnSubmit = null!;
    private Button btnClear = null!;
    private DataGridView dgvItems = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        mainLayout = new TableLayoutPanel();
        invoiceGroup = new GroupBox();
        productGroup = new GroupBox();
        itemsGroup = new GroupBox();
        invoiceLayout = new TableLayoutPanel();
        productLayout = new TableLayoutPanel();
        footerLayout = new TableLayoutPanel();
        heading = new Label();
        lblGrandTotal = new Label();
        lblInvoiceNo = new Label();
        lblInvoiceDate = new Label();
        lblCustomer = new Label();
        lblPhone = new Label();
        lblProduct = new Label();
        lblQuantity = new Label();
        lblGST = new Label();
        lblStockOnHand = new Label();
        lblTotal = new Label();
        txtInvoiceNo = new TextBox();
        dtInvoice = new DateTimePicker();
        txtCustomer = new TextBox();
        txtPhone = new TextBox();
        cbProduct = new ComboBox();
        numQuantity = new NumericUpDown();
        numGST = new NumericUpDown();
        txtTotal = new TextBox();
        btnPurchases = new Button();
        btnAdd = new Button();
        btnClear = new Button();
        btnSubmit = new Button();
        dgvItems = new DataGridView();
        ((ISupportInitialize)numQuantity).BeginInit();
        ((ISupportInitialize)numGST).BeginInit();
        ((ISupportInitialize)dgvItems).BeginInit();
        mainLayout.SuspendLayout();
        invoiceGroup.SuspendLayout();
        invoiceLayout.SuspendLayout();
        productGroup.SuspendLayout();
        productLayout.SuspendLayout();
        itemsGroup.SuspendLayout();
        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1150, 780);
        MinimumSize = new Size(1000, 700);
        Name = "SalesForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "BillingApp - Sales Entry";
        Font = new Font("Segoe UI", 10F);

        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.RowCount = 5;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 240F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Padding = new Padding(15);
        mainLayout.Controls.Add(heading, 0, 0);
        mainLayout.Controls.Add(invoiceGroup, 0, 1);
        mainLayout.Controls.Add(productGroup, 0, 2);
        mainLayout.Controls.Add(itemsGroup, 0, 3);
        mainLayout.Controls.Add(footerLayout, 0, 4);
        Controls.Add(mainLayout);

        footerLayout.ColumnCount = 2;
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        footerLayout.RowCount = 1;
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        footerLayout.Dock = DockStyle.Fill;
        footerLayout.Controls.Add(lblGrandTotal, 0, 0);
        footerLayout.Controls.Add(btnSubmit, 1, 0);

        heading.Text = "SALES ENTRY";
        heading.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        heading.ForeColor = Color.FromArgb(35, 65, 110);
        heading.Dock = DockStyle.Fill;
        heading.TextAlign = ContentAlignment.MiddleLeft;

        invoiceGroup.Text = "Invoice Details";
        invoiceGroup.Dock = DockStyle.Fill;
        invoiceGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        invoiceGroup.BackColor = Color.White;
        invoiceGroup.Padding = new Padding(10);
        invoiceGroup.Controls.Add(invoiceLayout);

        invoiceLayout.ColumnCount = 4;
        invoiceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.5F));
        invoiceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32.5F));
        invoiceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.5F));
        invoiceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32.5F));
        invoiceLayout.RowCount = 2;
        invoiceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        invoiceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        invoiceLayout.Padding = new Padding(8);
        invoiceLayout.Dock = DockStyle.Fill;
        invoiceLayout.Controls.Add(lblInvoiceNo, 0, 0);
        invoiceLayout.Controls.Add(txtInvoiceNo, 1, 0);
        invoiceLayout.Controls.Add(lblInvoiceDate, 2, 0);
        invoiceLayout.Controls.Add(dtInvoice, 3, 0);
        invoiceLayout.Controls.Add(lblCustomer, 0, 1);
        invoiceLayout.Controls.Add(txtCustomer, 1, 1);
        invoiceLayout.Controls.Add(lblPhone, 2, 1);
        invoiceLayout.Controls.Add(txtPhone, 3, 1);

        lblInvoiceNo.Text = "Invoice No";
        lblInvoiceNo.Dock = DockStyle.Fill;
        lblInvoiceNo.TextAlign = ContentAlignment.MiddleLeft;
        lblInvoiceDate.Text = "Invoice Date";
        lblInvoiceDate.Dock = DockStyle.Fill;
        lblInvoiceDate.TextAlign = ContentAlignment.MiddleLeft;
        lblCustomer.Text = "Customer Name";
        lblCustomer.Dock = DockStyle.Fill;
        lblCustomer.TextAlign = ContentAlignment.MiddleLeft;
        lblPhone.Text = "Phone";
        lblPhone.Dock = DockStyle.Fill;
        lblPhone.TextAlign = ContentAlignment.MiddleLeft;
        txtInvoiceNo.Text = "SAL-001";
        txtInvoiceNo.ReadOnly = true;
        dtInvoice.Format = DateTimePickerFormat.Short;
        dtInvoice.Value = DateTime.Today;

        productGroup.Text = "Product Entry";
        productGroup.Dock = DockStyle.Fill;
        productGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        productGroup.BackColor = Color.White;
        productGroup.Padding = new Padding(10);
        productGroup.Controls.Add(productLayout);

        productLayout.ColumnCount = 4;
        productLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.5F));
        productLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32.5F));
        productLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.5F));
        productLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32.5F));
        productLayout.RowCount = 4;
        productLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        productLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        productLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        productLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        productLayout.Padding = new Padding(8);
        productLayout.Dock = DockStyle.Fill;
        productLayout.Controls.Add(lblProduct, 0, 0);
        productLayout.Controls.Add(cbProduct, 1, 0);
        productLayout.Controls.Add(lblQuantity, 2, 0);
        productLayout.Controls.Add(numQuantity, 3, 0);
        productLayout.Controls.Add(lblGST, 0, 1);
        productLayout.Controls.Add(numGST, 1, 1);
        productLayout.Controls.Add(lblStockOnHand, 0, 2);
        productLayout.SetColumnSpan(lblStockOnHand, 2);
        productLayout.Controls.Add(lblTotal, 2, 1);
        productLayout.Controls.Add(txtTotal, 3, 1);
        productLayout.Controls.Add(btnPurchases, 0, 3);
        productLayout.SetColumnSpan(btnPurchases, 2);
        productLayout.Controls.Add(btnAdd, 2, 3);
        productLayout.Controls.Add(btnClear, 3, 3);

        lblProduct.Text = "Product Name";
        lblProduct.Dock = DockStyle.Fill;
        lblProduct.TextAlign = ContentAlignment.MiddleLeft;
        lblQuantity.Text = "Quantity";
        lblQuantity.Dock = DockStyle.Fill;
        lblQuantity.TextAlign = ContentAlignment.MiddleLeft;
        lblGST.Text = "GST %";
        lblGST.Dock = DockStyle.Fill;
        lblGST.TextAlign = ContentAlignment.MiddleLeft;
        lblStockOnHand.Text = "On hand: -";
        lblStockOnHand.Dock = DockStyle.Fill;
        lblStockOnHand.ForeColor = Color.FromArgb(90, 100, 115);
        lblTotal.Text = "Total Amount";
        lblTotal.Dock = DockStyle.Fill;
        lblTotal.TextAlign = ContentAlignment.MiddleLeft;

        numQuantity.Minimum = 1;
        numQuantity.Maximum = 1000000;
        numQuantity.Value = 1;
        numQuantity.ThousandsSeparator = true;
        numQuantity.TextAlign = HorizontalAlignment.Right;
        numGST.Minimum = 0;
        numGST.Maximum = 100;
        numGST.DecimalPlaces = 2;
        numGST.TextAlign = HorizontalAlignment.Right;
        txtTotal.ReadOnly = true;
        txtTotal.BackColor = Color.White;

        ConfigureEntryControl(txtInvoiceNo);
        ConfigureEntryControl(dtInvoice);
        ConfigureEntryControl(txtCustomer);
        ConfigureEntryControl(txtPhone);
        ConfigureEntryControl(cbProduct);
        cbProduct.DropDownStyle = ComboBoxStyle.DropDown;
        cbProduct.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        cbProduct.AutoCompleteSource = AutoCompleteSource.ListItems;
        ConfigureEntryControl(numQuantity);
        ConfigureEntryControl(numGST);
        ConfigureEntryControl(txtTotal);
        ConfigureActionButton(btnPurchases, "Purchase Entry", Color.FromArgb(100, 110, 125));
        ConfigureActionButton(btnAdd, "Add Item", Color.FromArgb(35, 110, 190));
        ConfigureActionButton(btnClear, "Clear", Color.FromArgb(100, 110, 125));
        ConfigureActionButton(btnSubmit, "Submit Sale", Color.FromArgb(38, 135, 105));
        btnSubmit.Margin = new Padding(6);

        itemsGroup.Text = "Sales Items";
        itemsGroup.Dock = DockStyle.Fill;
        itemsGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        itemsGroup.BackColor = Color.White;
        itemsGroup.Padding = new Padding(10);
        itemsGroup.Controls.Add(dgvItems);

        dgvItems.Dock = DockStyle.Fill;
        dgvItems.AutoGenerateColumns = false;
        dgvItems.AllowUserToAddRows = false;
        dgvItems.AllowUserToDeleteRows = false;
        dgvItems.ReadOnly = true;
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvItems.MultiSelect = false;
        dgvItems.RowHeadersVisible = false;
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvItems.BackgroundColor = Color.White;
        dgvItems.BorderStyle = BorderStyle.None;
        dgvItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvItems.EnableHeadersVisualStyles = false;
        dgvItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(35, 65, 110);
        dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dgvItems.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
        dgvItems.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 250);
        dgvItems.DefaultCellStyle.SelectionForeColor = Color.Black;
        dgvItems.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
        dgvItems.ColumnHeadersHeight = 38;
        dgvItems.RowTemplate.Height = 40;
        dgvItems.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn
            {
                Name = "SerialNo",
                HeaderText = "S.No",
                ValueType = typeof(string),
                Width = 60,
                MinimumWidth = 60,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                DataPropertyName = "ProductName",
                HeaderText = "Product",
                FillWeight = 180,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                DataPropertyName = "Quantity",
                HeaderText = "Qty",
                FillWeight = 65,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                Name = "UnitPrice",
                DataPropertyName = "UnitPrice",
                HeaderText = "Unit Price",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight },
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                Name = "GST",
                DataPropertyName = "GST",
                HeaderText = "GST %",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" },
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                Name = "Total",
                DataPropertyName = "Total",
                HeaderText = "Total",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight },
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewButtonColumn
            {
                Name = "Delete",
                HeaderText = "",
                Text = "X",
                UseColumnTextForButtonValue = true,
                Width = 55,
                MinimumWidth = 55,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                FlatStyle = FlatStyle.Flat,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    ForeColor = Color.Firebrick,
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold)
                }
            }
        });

        lblGrandTotal.Text = "Grand Total: ₹0.00";
        lblGrandTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblGrandTotal.ForeColor = Color.FromArgb(35, 65, 110);
        lblGrandTotal.Dock = DockStyle.Fill;
        lblGrandTotal.TextAlign = ContentAlignment.MiddleRight;

        mainLayout.ResumeLayout(false);
        invoiceGroup.ResumeLayout(false);
        invoiceLayout.ResumeLayout(false);
        productGroup.ResumeLayout(false);
        productLayout.ResumeLayout(false);
        itemsGroup.ResumeLayout(false);
        footerLayout.ResumeLayout(false);
        ((ISupportInitialize)numQuantity).EndInit();
        ((ISupportInitialize)numGST).EndInit();
        ((ISupportInitialize)dgvItems).EndInit();
        ResumeLayout(false);
    }

    private static void ConfigureEntryControl(Control control)
    {
        control.Font = new Font("Segoe UI", 10F);
        control.Margin = new Padding(3, 6, 10, 6);
        control.Dock = DockStyle.Fill;
    }

    private static void ConfigureActionButton(Button button, string text, Color color)
    {
        button.Text = text;
        button.Dock = DockStyle.Fill;
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
    }
}
