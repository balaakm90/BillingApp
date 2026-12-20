using BillingApp.Forms.Purchases;

namespace BillingApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new PurchaseForm());
    }
}
