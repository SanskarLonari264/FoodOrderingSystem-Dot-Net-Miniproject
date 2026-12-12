using System;
using System.ComponentModel.DataAnnotations;

namespace FoodOrderingSystem.Models
{
    public class Bill
    {
        [Key]
        public int BillId { get; set; }

        public int OrderId { get; set; }

        public DateTime BillDate { get; set; } = DateTime.Now;

        public decimal Subtotal { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
