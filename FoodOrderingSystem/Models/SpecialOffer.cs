using System.ComponentModel.DataAnnotations;

namespace FoodOrderingSystem.Models
{
    public class SpecialOffer
    {
        [Key]
        public int OfferId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal? DiscountPercent { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; }
    }
}