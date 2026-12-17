namespace ShopSystem;

public class InventoryService : IInventoryService
{
    private readonly IReadOnlyDictionary<int, int> _stock;

    public InventoryService(IReadOnlyDictionary<int, int> stock)
    {
        _stock = stock;
    }

    public bool CheckStock(int productId, int quantity)
    {
        return quantity > 0
            && _stock.TryGetValue(productId, out int available)
            && available >= quantity;
    }
}
