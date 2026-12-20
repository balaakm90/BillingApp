using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BillingApp.Models;

namespace BillingApp.Forms.Purchases
{
    partial class PurchaseForm
    {
        private IContainer components = null!;

        private TableLayoutPanel mainLayout = null!;
        private GroupBox purchaseGroup = null!;
        private GroupBox productGroup = null!;
        private GroupBox gridGroup = null!;
        private TableLayoutPanel purchaseLayout = null!;
        private TableLayoutPanel productLayout = null!;
        private Label heading = null!;
        private Label lblGrandTotal = null!;
        private Label lblPurchaseNo = null!;
        private Label lblPurchaseDate = null!;
        private Label lblSupplier = null!;
        private Label lblInvoiceNo = null!;
        private Label lblProduct = null!;
        private Label lblQuantity = null!;
        private Label lblPurchasePrice = null!;
        private Label lblSellingPrice = null!;
        private Label lblMRP = null!;
        private Label lblGST = null!;
        private Label lblTotal = null!;
        private TextBox txtPurchaseNo = null!;
        private DateTimePicker dtPurchase = null!;
        private TextBox txtSupplier = null!;
        private TextBox txtInvoiceNo = null!;
        private TextBox txtProduct = null!;
        private NumericUpDown numQuantity = null!;
        private NumericUpDown numPurchasePrice = null!;
        private NumericUpDown numSellingPrice = null!;
        private NumericUpDown numMRP = null!;
        private NumericUpDown numGST = null!;
        private TextBox txtTotal = null!;
        private Button btnAdd = null!;
        private Button btnClear = null!;
        private DataGridView dgvItems = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            mainLayout = new TableLayoutPanel();
            heading = new Label();
            purchaseGroup = new GroupBox();
            purchaseLayout = new TableLayoutPanel();
            lblPurchaseNo = new Label();
            txtPurchaseNo = new TextBox();
            lblPurchaseDate = new Label();
            dtPurchase = new DateTimePicker();
            lblSupplier = new Label();
            txtSupplier = new TextBox();
            lblInvoiceNo = new Label();
            txtInvoiceNo = new TextBox();
            productGroup = new GroupBox();
            productLayout = new TableLayoutPanel();
            lblProduct = new Label();
            txtProduct = new TextBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            lblPurchasePrice = new Label();
            numPurchasePrice = new NumericUpDown();
            lblSellingPrice = new Label();
            numSellingPrice = new NumericUpDown();
            lblMRP = new Label();
            numMRP = new NumericUpDown();
            lblGST = new Label();
            numGST = new NumericUpDown();
            lblTotal = new Label();
            txtTotal = new TextBox();
            btnAdd = new Button();
            btnClear = new Button();
            gridGroup = new GroupBox();
            dgvItems = new DataGridView();
            lblGrandTotal = new Label();
            mainLayout.SuspendLayout();
            purchaseGroup.SuspendLayout();
            purchaseLayout.SuspendLayout();
            productGroup.SuspendLayout();
            productLayout.SuspendLayout();
            ((ISupportInitialize)numQuantity).BeginInit();
            ((ISupportInitialize)numPurchasePrice).BeginInit();
            ((ISupportInitialize)numSellingPrice).BeginInit();
            ((ISupportInitialize)numMRP).BeginInit();
            ((ISupportInitialize)numGST).BeginInit();
            gridGroup.SuspendLayout();
            ((ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // mainLayout
            // 
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(heading, 0, 0);
            mainLayout.Controls.Add(purchaseGroup, 0, 1);
            mainLayout.Controls.Add(productGroup, 0, 2);
            mainLayout.Controls.Add(gridGroup, 0, 3);
            mainLayout.Controls.Add(lblGrandTotal, 0, 4);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Name = "mainLayout";
            mainLayout.Padding = new Padding(15);
            mainLayout.RowCount = 5;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 240F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            mainLayout.Size = new Size(1150, 749);
            mainLayout.TabIndex = 0;
            // 
            // heading
            // 
            heading.Dock = DockStyle.Fill;
            heading.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(35, 65, 110);
            heading.Location = new Point(18, 15);
            heading.Name = "heading";
            heading.Size = new Size(1114, 55);
            heading.TabIndex = 0;
            heading.Text = "PURCHASE ENTRY";
            heading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // purchaseGroup
            // 
            purchaseGroup.BackColor = Color.White;
            purchaseGroup.Controls.Add(purchaseLayout);
            purchaseGroup.Dock = DockStyle.Fill;
            purchaseGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            purchaseGroup.Location = new Point(18, 73);
            purchaseGroup.Name = "purchaseGroup";
            purchaseGroup.Padding = new Padding(10);
            purchaseGroup.Size = new Size(1114, 139);
            purchaseGroup.TabIndex = 1;
            purchaseGroup.TabStop = false;
            purchaseGroup.Text = "Purchase Details";
            // 
            // purchaseLayout
            // 
            purchaseLayout.ColumnCount = 4;
            purchaseLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.5F));
            purchaseLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32.5F));
            purchaseLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.5F));
            purchaseLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32.5F));
            purchaseLayout.Controls.Add(lblPurchaseNo, 0, 0);
            purchaseLayout.Controls.Add(txtPurchaseNo, 1, 0);
            purchaseLayout.Controls.Add(lblPurchaseDate, 2, 0);
            purchaseLayout.Controls.Add(dtPurchase, 3, 0);
            purchaseLayout.Controls.Add(lblSupplier, 0, 1);
            purchaseLayout.Controls.Add(txtSupplier, 1, 1);
            purchaseLayout.Controls.Add(lblInvoiceNo, 2, 1);
            purchaseLayout.Controls.Add(txtInvoiceNo, 3, 1);
            purchaseLayout.Dock = DockStyle.Fill;
            purchaseLayout.Location = new Point(10, 28);
            purchaseLayout.Name = "purchaseLayout";
            purchaseLayout.Padding = new Padding(8);
            purchaseLayout.RowCount = 2;
            purchaseLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            purchaseLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            purchaseLayout.Size = new Size(1094, 101);
            purchaseLayout.TabIndex = 0;
            // 
            // lblPurchaseNo
            // 
            lblPurchaseNo.AutoEllipsis = true;
            lblPurchaseNo.Dock = DockStyle.Fill;
            lblPurchaseNo.Font = new Font("Segoe UI", 9F);
            lblPurchaseNo.Location = new Point(11, 8);
            lblPurchaseNo.Name = "lblPurchaseNo";
            lblPurchaseNo.Size = new Size(182, 42);
            lblPurchaseNo.TabIndex = 0;
            lblPurchaseNo.Text = "Purchase No";
            lblPurchaseNo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPurchaseNo
            // 
            txtPurchaseNo.Dock = DockStyle.Fill;
            txtPurchaseNo.Font = new Font("Segoe UI", 10F);
            txtPurchaseNo.Location = new Point(199, 14);
            txtPurchaseNo.Margin = new Padding(3, 6, 10, 6);
            txtPurchaseNo.Name = "txtPurchaseNo";
            txtPurchaseNo.ReadOnly = true;
            txtPurchaseNo.Size = new Size(337, 25);
            txtPurchaseNo.TabIndex = 1;
            txtPurchaseNo.Text = "PUR-001";
            // 
            // lblPurchaseDate
            // 
            lblPurchaseDate.AutoEllipsis = true;
            lblPurchaseDate.Dock = DockStyle.Fill;
            lblPurchaseDate.Font = new Font("Segoe UI", 9F);
            lblPurchaseDate.Location = new Point(549, 8);
            lblPurchaseDate.Name = "lblPurchaseDate";
            lblPurchaseDate.Size = new Size(182, 42);
            lblPurchaseDate.TabIndex = 2;
            lblPurchaseDate.Text = "Purchase Date";
            lblPurchaseDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtPurchase
            // 
            dtPurchase.Dock = DockStyle.Fill;
            dtPurchase.Font = new Font("Segoe UI", 10F);
            dtPurchase.Format = DateTimePickerFormat.Short;
            dtPurchase.Location = new Point(737, 14);
            dtPurchase.Margin = new Padding(3, 6, 10, 6);
            dtPurchase.Name = "dtPurchase";
            dtPurchase.Size = new Size(339, 25);
            dtPurchase.TabIndex = 3;
            dtPurchase.Value = new DateTime(2026, 12, 20, 0, 0, 0, 0);
            // 
            // lblSupplier
            // 
            lblSupplier.AutoEllipsis = true;
            lblSupplier.Dock = DockStyle.Fill;
            lblSupplier.Font = new Font("Segoe UI", 9F);
            lblSupplier.Location = new Point(11, 50);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(182, 43);
            lblSupplier.TabIndex = 4;
            lblSupplier.Text = "Supplier Name";
            lblSupplier.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSupplier
            // 
            txtSupplier.Dock = DockStyle.Fill;
            txtSupplier.Font = new Font("Segoe UI", 10F);
            txtSupplier.Location = new Point(199, 56);
            txtSupplier.Margin = new Padding(3, 6, 10, 6);
            txtSupplier.Name = "txtSupplier";
            txtSupplier.Size = new Size(337, 25);
            txtSupplier.TabIndex = 5;
            // 
            // lblInvoiceNo
            // 
            lblInvoiceNo.AutoEllipsis = true;
            lblInvoiceNo.Dock = DockStyle.Fill;
            lblInvoiceNo.Font = new Font("Segoe UI", 9F);
            lblInvoiceNo.Location = new Point(549, 50);
            lblInvoiceNo.Name = "lblInvoiceNo";
            lblInvoiceNo.Size = new Size(182, 43);
            lblInvoiceNo.TabIndex = 6;
            lblInvoiceNo.Text = "Invoice No";
            lblInvoiceNo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtInvoiceNo
            // 
            txtInvoiceNo.Dock = DockStyle.Fill;
            txtInvoiceNo.Font = new Font("Segoe UI", 10F);
            txtInvoiceNo.Location = new Point(737, 56);
            txtInvoiceNo.Margin = new Padding(3, 6, 10, 6);
            txtInvoiceNo.Name = "txtInvoiceNo";
            txtInvoiceNo.Size = new Size(339, 25);
            txtInvoiceNo.TabIndex = 7;
            // 
            // productGroup
            // 
            productGroup.BackColor = Color.White;
            productGroup.Controls.Add(productLayout);
            productGroup.Dock = DockStyle.Fill;
            productGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            productGroup.Location = new Point(18, 218);
            productGroup.Name = "productGroup";
            productGroup.Padding = new Padding(10);
            productGroup.Size = new Size(1114, 234);
            productGroup.TabIndex = 2;
            productGroup.TabStop = false;
            productGroup.Text = "Product Entry";
            // 
            // productLayout
            // 
            productLayout.ColumnCount = 6;
            productLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.6667F));
            productLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21.6667F));
            productLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.6667F));
            productLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21.6667F));
            productLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.6667F));
            productLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21.6667F));
            productLayout.Controls.Add(lblProduct, 0, 0);
            productLayout.Controls.Add(txtProduct, 1, 0);
            productLayout.Controls.Add(lblQuantity, 2, 0);
            productLayout.Controls.Add(numQuantity, 3, 0);
            productLayout.Controls.Add(lblPurchasePrice, 4, 0);
            productLayout.Controls.Add(numPurchasePrice, 5, 0);
            productLayout.Controls.Add(lblSellingPrice, 0, 1);
            productLayout.Controls.Add(numSellingPrice, 1, 1);
            productLayout.Controls.Add(lblMRP, 2, 1);
            productLayout.Controls.Add(numMRP, 3, 1);
            productLayout.Controls.Add(lblGST, 4, 1);
            productLayout.Controls.Add(numGST, 5, 1);
            productLayout.Controls.Add(lblTotal, 0, 2);
            productLayout.Controls.Add(txtTotal, 1, 2);
            productLayout.Controls.Add(btnAdd, 2, 3);
            productLayout.Controls.Add(btnClear, 4, 3);
            productLayout.Dock = DockStyle.Fill;
            productLayout.Location = new Point(10, 28);
            productLayout.Name = "productLayout";
            productLayout.Padding = new Padding(8);
            productLayout.RowCount = 4;
            productLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            productLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            productLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            productLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            productLayout.Size = new Size(1094, 196);
            productLayout.TabIndex = 0;
            // 
            // lblProduct
            // 
            lblProduct.AutoEllipsis = true;
            lblProduct.Dock = DockStyle.Fill;
            lblProduct.Font = new Font("Segoe UI", 9F);
            lblProduct.Location = new Point(11, 8);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(119, 45);
            lblProduct.TabIndex = 0;
            lblProduct.Text = "Product Name";
            lblProduct.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtProduct
            // 
            txtProduct.Dock = DockStyle.Fill;
            txtProduct.Font = new Font("Segoe UI", 10F);
            txtProduct.Location = new Point(136, 14);
            txtProduct.Margin = new Padding(3, 6, 10, 6);
            txtProduct.Name = "txtProduct";
            txtProduct.Size = new Size(220, 25);
            txtProduct.TabIndex = 1;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoEllipsis = true;
            lblQuantity.Dock = DockStyle.Fill;
            lblQuantity.Font = new Font("Segoe UI", 9F);
            lblQuantity.Location = new Point(369, 8);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(119, 45);
            lblQuantity.TabIndex = 2;
            lblQuantity.Text = "Quantity";
            lblQuantity.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numQuantity
            // 
            numQuantity.Dock = DockStyle.Fill;
            numQuantity.Font = new Font("Segoe UI", 10F);
            numQuantity.Location = new Point(494, 14);
            numQuantity.Margin = new Padding(3, 6, 10, 6);
            numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(220, 25);
            numQuantity.TabIndex = 3;
            numQuantity.TextAlign = HorizontalAlignment.Right;
            numQuantity.ThousandsSeparator = true;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPurchasePrice
            // 
            lblPurchasePrice.AutoEllipsis = true;
            lblPurchasePrice.Dock = DockStyle.Fill;
            lblPurchasePrice.Font = new Font("Segoe UI", 9F);
            lblPurchasePrice.Location = new Point(727, 8);
            lblPurchasePrice.Name = "lblPurchasePrice";
            lblPurchasePrice.Size = new Size(119, 45);
            lblPurchasePrice.TabIndex = 4;
            lblPurchasePrice.Text = "Purchase Price";
            lblPurchasePrice.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numPurchasePrice
            // 
            numPurchasePrice.DecimalPlaces = 2;
            numPurchasePrice.Dock = DockStyle.Fill;
            numPurchasePrice.Font = new Font("Segoe UI", 10F);
            numPurchasePrice.Location = new Point(852, 14);
            numPurchasePrice.Margin = new Padding(3, 6, 10, 6);
            numPurchasePrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numPurchasePrice.Name = "numPurchasePrice";
            numPurchasePrice.Size = new Size(224, 25);
            numPurchasePrice.TabIndex = 5;
            numPurchasePrice.TextAlign = HorizontalAlignment.Right;
            numPurchasePrice.ThousandsSeparator = true;
            // 
            // lblSellingPrice
            // 
            lblSellingPrice.AutoEllipsis = true;
            lblSellingPrice.Dock = DockStyle.Fill;
            lblSellingPrice.Font = new Font("Segoe UI", 9F);
            lblSellingPrice.Location = new Point(11, 53);
            lblSellingPrice.Name = "lblSellingPrice";
            lblSellingPrice.Size = new Size(119, 45);
            lblSellingPrice.TabIndex = 6;
            lblSellingPrice.Text = "Selling Price";
            lblSellingPrice.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numSellingPrice
            // 
            numSellingPrice.DecimalPlaces = 2;
            numSellingPrice.Dock = DockStyle.Fill;
            numSellingPrice.Font = new Font("Segoe UI", 10F);
            numSellingPrice.Location = new Point(136, 59);
            numSellingPrice.Margin = new Padding(3, 6, 10, 6);
            numSellingPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numSellingPrice.Name = "numSellingPrice";
            numSellingPrice.Size = new Size(220, 25);
            numSellingPrice.TabIndex = 7;
            numSellingPrice.TextAlign = HorizontalAlignment.Right;
            numSellingPrice.ThousandsSeparator = true;
            // 
            // lblMRP
            // 
            lblMRP.AutoEllipsis = true;
            lblMRP.Dock = DockStyle.Fill;
            lblMRP.Font = new Font("Segoe UI", 9F);
            lblMRP.Location = new Point(369, 53);
            lblMRP.Name = "lblMRP";
            lblMRP.Size = new Size(119, 45);
            lblMRP.TabIndex = 8;
            lblMRP.Text = "MRP";
            lblMRP.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numMRP
            // 
            numMRP.DecimalPlaces = 2;
            numMRP.Dock = DockStyle.Fill;
            numMRP.Font = new Font("Segoe UI", 10F);
            numMRP.Location = new Point(494, 59);
            numMRP.Margin = new Padding(3, 6, 10, 6);
            numMRP.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numMRP.Name = "numMRP";
            numMRP.Size = new Size(220, 25);
            numMRP.TabIndex = 9;
            numMRP.TextAlign = HorizontalAlignment.Right;
            numMRP.ThousandsSeparator = true;
            // 
            // lblGST
            // 
            lblGST.AutoEllipsis = true;
            lblGST.Dock = DockStyle.Fill;
            lblGST.Font = new Font("Segoe UI", 9F);
            lblGST.Location = new Point(727, 53);
            lblGST.Name = "lblGST";
            lblGST.Size = new Size(119, 45);
            lblGST.TabIndex = 10;
            lblGST.Text = "GST %";
            lblGST.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numGST
            // 
            numGST.DecimalPlaces = 2;
            numGST.Dock = DockStyle.Fill;
            numGST.Font = new Font("Segoe UI", 10F);
            numGST.Location = new Point(852, 59);
            numGST.Margin = new Padding(3, 6, 10, 6);
            numGST.Name = "numGST";
            numGST.Size = new Size(224, 25);
            numGST.TabIndex = 11;
            numGST.TextAlign = HorizontalAlignment.Right;
            numGST.ThousandsSeparator = true;
            // 
            // lblTotal
            // 
            lblTotal.AutoEllipsis = true;
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("Segoe UI", 9F);
            lblTotal.Location = new Point(11, 98);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(119, 45);
            lblTotal.TabIndex = 12;
            lblTotal.Text = "Total Amount";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTotal
            // 
            txtTotal.BackColor = Color.White;
            txtTotal.Dock = DockStyle.Fill;
            txtTotal.Font = new Font("Segoe UI", 10F);
            txtTotal.Location = new Point(136, 104);
            txtTotal.Margin = new Padding(3, 6, 10, 6);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(220, 25);
            txtTotal.TabIndex = 13;
            txtTotal.Text = "0.00";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(35, 110, 190);
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(369, 146);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(119, 39);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Add Item";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(100, 110, 125);
            btnClear.Dock = DockStyle.Fill;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(727, 146);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(119, 39);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // gridGroup
            // 
            gridGroup.BackColor = Color.White;
            gridGroup.Controls.Add(dgvItems);
            gridGroup.Dock = DockStyle.Fill;
            gridGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gridGroup.Location = new Point(18, 458);
            gridGroup.Name = "gridGroup";
            gridGroup.Padding = new Padding(10);
            gridGroup.Size = new Size(1114, 218);
            gridGroup.TabIndex = 3;
            gridGroup.TabStop = false;
            gridGroup.Text = "Added Purchase Items";
            // 
            // dgvItems
            // 
            dgvItems.AutoGenerateColumns = false;
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 248, 252);
            dgvItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.BackgroundColor = Color.White;
            dgvItems.BorderStyle = BorderStyle.None;
            dgvItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(35, 65, 110);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvItems.ColumnHeadersHeight = 38;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvItems.DefaultCellStyle = dataGridViewCellStyle3;
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.EnableHeadersVisualStyles = false;
            dgvItems.Location = new Point(10, 28);
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowTemplate.Height = 40;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(1094, 180);
            dgvItems.TabIndex = 0;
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
                    Name = "AvailableQuantity",
                    DataPropertyName = "AvailableQuantity",
                    HeaderText = "On Hand",
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" },
                    SortMode = DataGridViewColumnSortMode.NotSortable
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "PurchasePrice",
                    DataPropertyName = "PurchasePrice",
                    HeaderText = "Purchase Price",
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight },
                    SortMode = DataGridViewColumnSortMode.NotSortable
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "SellingPrice",
                    DataPropertyName = "SellingPrice",
                    HeaderText = "Selling Price",
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight },
                    SortMode = DataGridViewColumnSortMode.NotSortable
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "MRP",
                    DataPropertyName = "MRP",
                    HeaderText = "MRP",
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
                        Font = new Font("Segoe UI", 11, FontStyle.Bold)
                    }
                }
            });
            // 
            // lblGrandTotal
            // 
            lblGrandTotal.Dock = DockStyle.Fill;
            lblGrandTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblGrandTotal.ForeColor = Color.FromArgb(35, 65, 110);
            lblGrandTotal.Location = new Point(18, 679);
            lblGrandTotal.Name = "lblGrandTotal";
            lblGrandTotal.Size = new Size(1114, 55);
            lblGrandTotal.TabIndex = 4;
            lblGrandTotal.Text = "Grand Total: ₹0.00";
            lblGrandTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // PurchaseForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1150, 749);
            Controls.Add(mainLayout);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1000, 700);
            Name = "PurchaseForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BillingApp - Purchase Entry";
            mainLayout.ResumeLayout(false);
            purchaseGroup.ResumeLayout(false);
            purchaseLayout.ResumeLayout(false);
            purchaseLayout.PerformLayout();
            productGroup.ResumeLayout(false);
            productLayout.ResumeLayout(false);
            productLayout.PerformLayout();
            ((ISupportInitialize)numQuantity).EndInit();
            ((ISupportInitialize)numPurchasePrice).EndInit();
            ((ISupportInitialize)numSellingPrice).EndInit();
            ((ISupportInitialize)numMRP).EndInit();
            ((ISupportInitialize)numGST).EndInit();
            gridGroup.ResumeLayout(false);
            ((ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}