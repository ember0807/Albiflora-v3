namespace Albiflora.API.Entities
{
    public class BouquetItem
    {
        public int Id { get; set; }
        public int BouquetId { get; set; }
        public int InventoryItemId { get; set; } // Ссылка на товар на складе
        public int Quantity { get; set; }        // Сколько штук взяли

        public InventoryItem InventoryItem { get; set; }
    }
}