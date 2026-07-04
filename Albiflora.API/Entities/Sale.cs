namespace Albiflora.API.Entities
{
    public class Sale
    {
        public int Id { get; set; }

        public int? InventoryItemId { get; set; }
        public InventoryItem? InventoryItem { get; set; }

        // Жесткая прямая связь с магазином
        public int ShopId { get; set; }
        public Shop? Shop { get; set; }


        public string ItemName { get; set; } = string.Empty;

        public int Quantity { get; set; }
        public decimal FinalPrice { get; set; } // Цена за единицу товара с учетом скидок
        public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    }
}
