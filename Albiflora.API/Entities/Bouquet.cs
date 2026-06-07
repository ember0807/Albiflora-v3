namespace Albiflora.API.Entities
{
    public class Bouquet
    {
        public int Id { get; set; }
        public int ShopId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string PhotoUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Связь с составом букета
        public List<BouquetItem> Ingredients { get; set; } = new List<BouquetItem>();
    }
}