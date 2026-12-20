using BillingApp.Forms.Purchases;
using BillingApp.Forms.Sales;

namespace BillingApp.Forms.Dashboard;

public partial class DashboardForm : Form
{
    public DashboardForm()
    {
        InitializeComponent();

        btnPurchases.Click += (_, _) => OpenForm<PurchaseForm>();
        btnSales.Click += (_, _) => OpenForm<SalesForm>();
    }

    private void OpenForm<TForm>() where TForm : Form, new()
    {
        using TForm form = new();
        form.ShowDialog(this);
    }
}
