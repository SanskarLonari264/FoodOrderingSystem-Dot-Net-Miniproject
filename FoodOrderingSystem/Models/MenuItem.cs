namespace FoodOrderingSystem.Models
{
    public class MenuItem
    {
        public int MenuItemId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public string? Category { get; set; }

        public bool IsAvailable { get; set; }
    }
}