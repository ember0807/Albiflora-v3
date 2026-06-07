namespace Albiflora.API.DTOs
{
    public class InventorySupplyDto
    {
        public int ShopId { get; set; }
        public string FlowerName { get; set; }
        public string Variety { get; set; }
        public int Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }

        // Поле необязательное, если цветок уже есть в базе
        public int? FlowerId { get; set; }
    }
}