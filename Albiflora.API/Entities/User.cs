namespace Albiflora.API.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty; // не забыть переделать
        public string Role { get; set; } = "user"; // "admin", "user", "Florist"

        // Привязка к магазину (может быть пустым для обычных клиентов или глобального директора)
        public int? ShopId { get; set; }
        public Shop? Shop { get; set; } //  nullable  ?, чтобы не было ошибок типизации

        // ---  ПОЛЯ ДЛЯ VIP-ТАРИФА ДИРЕКТОРА ---
        public int TariffPlan { get; set; } = 0; // 0: Free, 1: Pro (1 shop), 2: Business (3 shops)
        public bool IsSubscriptionActive { get; set; } = false;

        // связь, чтобы директор мог владеть несколькими магазинами
        public ICollection<Shop> OwnedShops { get; set; } = new List<Shop>();
        public DateTime? SubscriptionEndDate { get; set; } // Дата окончания действия VIP
    }
}