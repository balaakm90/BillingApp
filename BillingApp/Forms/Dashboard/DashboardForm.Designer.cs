using System.ComponentModel;
using System.Drawing;

namespace BillingApp.Forms.Dashboard;

partial class DashboardForm
{
    private IContainer components = null!;
    private TableLayoutPanel mainLayout = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private TableLayoutPanel actionsLayout = null!;
    private Panel purchasePanel = null!;
    private Panel salesPanel = null!;
    private Label lblPurchaseTitle = null!;
    private Label lblPurchaseDescription = null!;
    private Label lblSalesTitle = null!;
    private Label lblSalesDescription = null!;
    private Button btnPurchases = null!;
    private Button btnSales = null!;
    private Label lblFooter = null!;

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
        lblTitle = new Label();
        lblSubtitle = new Label();
        actionsLayout = new TableLayoutPanel();
        purchasePanel = new Panel();
        salesPanel = new Panel();
        lblPurchaseTitle = new Label();
        lblPurchaseDescription = new Label();
        lblSalesTitle = new Label();
        lblSalesDescription = new Label();
        btnPurchases = new Button();
        btnSales = new Button();
        lblFooter = new Label();
        mainLayout.SuspendLayout();
        actionsLayout.SuspendLayout();
        purchasePanel.SuspendLayout();
        salesPanel.SuspendLayout();
        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1000, 650);
        MinimumSize = new Size(850, 560);
        Name = "DashboardForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "BillingApp - Dashboard";
        Font = new Font("Segoe UI", 10F);

        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.RowCount = 4;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 115F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Padding = new Padding(48, 30, 48, 20);
        mainLayout.Controls.Add(lblTitle, 0, 0);
        mainLayout.Controls.Add(lblSubtitle, 0, 1);
        mainLayout.Controls.Add(actionsLayout, 0, 2);
        mainLayout.Controls.Add(lblFooter, 0, 3);
        Controls.Add(mainLayout);

        lblTitle.Text = "BillingApp";
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(35, 65, 110);
        lblTitle.TextAlign = ContentAlignment.BottomLeft;

        lblSubtitle.Text = "Choose an area to get started";
        lblSubtitle.Dock = DockStyle.Fill;
        lblSubtitle.Font = new Font("Segoe UI", 14F);
        lblSubtitle.ForeColor = Color.FromArgb(90, 100, 115);
        lblSubtitle.TextAlign = ContentAlignment.TopLeft;

        actionsLayout.ColumnCount = 2;
        actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        actionsLayout.RowCount = 1;
        actionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        actionsLayout.Dock = DockStyle.Fill;
        actionsLayout.Padding = new Padding(0, 20, 0, 20);
        actionsLayout.Controls.Add(purchasePanel, 0, 0);
        actionsLayout.Controls.Add(salesPanel, 1, 0);

        purchasePanel.BackColor = Color.White;
        purchasePanel.Dock = DockStyle.Fill;
        purchasePanel.Margin = new Padding(0, 0, 12, 0);
        purchasePanel.Padding = new Padding(24);
        purchasePanel.Controls.Add(lblPurchaseTitle);
        purchasePanel.Controls.Add(lblPurchaseDescription);
        purchasePanel.Controls.Add(btnPurchases);

        lblPurchaseTitle.Text = "Purchases";
        lblPurchaseTitle.Dock = DockStyle.Top;
        lblPurchaseTitle.Height = 55;
        lblPurchaseTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblPurchaseTitle.ForeColor = Color.FromArgb(35, 65, 110);
        lblPurchaseTitle.TextAlign = ContentAlignment.MiddleLeft;

        lblPurchaseDescription.Text = "Record incoming stock, supplier details, and purchase costs.";
        lblPurchaseDescription.Dock = DockStyle.Top;
        lblPurchaseDescription.Height = 75;
        lblPurchaseDescription.Font = new Font("Segoe UI", 11F);
        lblPurchaseDescription.ForeColor = Color.FromArgb(90, 100, 115);
        lblPurchaseDescription.TextAlign = ContentAlignment.TopLeft;

        btnPurchases.Text = "Open Purchases";
        btnPurchases.Dock = DockStyle.Bottom;
        btnPurchases.Height = 48;
        btnPurchases.BackColor = Color.FromArgb(35, 110, 190);
        btnPurchases.ForeColor = Color.White;
        btnPurchases.FlatStyle = FlatStyle.Flat;
        btnPurchases.FlatAppearance.BorderSize = 0;
        btnPurchases.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnPurchases.UseVisualStyleBackColor = false;

        salesPanel.BackColor = Color.White;
        salesPanel.Dock = DockStyle.Fill;
        salesPanel.Margin = new Padding(12, 0, 0, 0);
        salesPanel.Padding = new Padding(24);
        salesPanel.Controls.Add(lblSalesTitle);
        salesPanel.Controls.Add(lblSalesDescription);
        salesPanel.Controls.Add(btnSales);

        lblSalesTitle.Text = "Sales";
        lblSalesTitle.Dock = DockStyle.Top;
        lblSalesTitle.Height = 55;
        lblSalesTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblSalesTitle.ForeColor = Color.FromArgb(35, 65, 110);
        lblSalesTitle.TextAlign = ContentAlignment.MiddleLeft;

        lblSalesDescription.Text = "Create customer invoices, add products, and review sales totals.";
        lblSalesDescription.Dock = DockStyle.Top;
        lblSalesDescription.Height = 75;
        lblSalesDescription.Font = new Font("Segoe UI", 11F);
        lblSalesDescription.ForeColor = Color.FromArgb(90, 100, 115);
        lblSalesDescription.TextAlign = ContentAlignment.TopLeft;

        btnSales.Text = "Open Sales";
        btnSales.Dock = DockStyle.Bottom;
        btnSales.Height = 48;
        btnSales.BackColor = Color.FromArgb(38, 135, 105);
        btnSales.ForeColor = Color.White;
        btnSales.FlatStyle = FlatStyle.Flat;
        btnSales.FlatAppearance.BorderSize = 0;
        btnSales.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnSales.UseVisualStyleBackColor = false;

        lblFooter.Text = "BillingApp";
        lblFooter.Dock = DockStyle.Fill;
        lblFooter.ForeColor = Color.FromArgb(125, 130, 140);
        lblFooter.TextAlign = ContentAlignment.MiddleRight;

        mainLayout.ResumeLayout(false);
        actionsLayout.ResumeLayout(false);
        purchasePanel.ResumeLayout(false);
        salesPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
