using System.Text.Json;
using BillingApp.Models;

namespace BillingApp.Services;

public sealed class PurchaseItemStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string directoryPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BillingApp");

    public string FilePath => Path.Combine(directoryPath, "purchased-items.json");

    public List<PurchaseItem> LoadItems()
    {
        Directory.CreateDirectory(directoryPath);

        if (!File.Exists(FilePath))
        {
            SaveItems(Array.Empty<PurchaseItem>());
            return [];
        }

        string json = File.ReadAllText(FilePath);
        List<PurchaseItem> items = JsonSerializer.Deserialize<List<PurchaseItem>>(json, SerializerOptions)
            ?? throw new JsonException("The purchased items file contains no JSON array.");

        foreach (PurchaseItem item in items)
            item.AvailableQuantity ??= item.Quantity;

        return items;
    }

    public void SaveItems(IEnumerable<PurchaseItem> items)
    {
        Directory.CreateDirectory(directoryPath);

        string temporaryPath = FilePath + ".tmp";
        string json = JsonSerializer.Serialize(items, SerializerOptions);
        File.WriteAllText(temporaryPath, json);
        File.Move(temporaryPath, FilePath, overwrite: true);
    }
}
