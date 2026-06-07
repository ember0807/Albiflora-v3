public class CreateBouquetDto
{
    public int ShopId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public List<IngredientDto> Ingredients { get; set; } // Список { InventoryItemId, Quantity }
}

public class IngredientDto
{
    public int InventoryItemId { get; set; }
    public int Quantity { get; set; }
}