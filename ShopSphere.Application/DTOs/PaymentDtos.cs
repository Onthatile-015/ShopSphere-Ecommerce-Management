using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace ShopSphere.Application.DTOs
{
    public class PayOrderDto
    {
        [Range(1, int.MaxValue)]
        public int OrderId { get; set; }

        [Required]
        public string Method { get; set; } = string.Empty; // Card, EFT or CashOnDelivery
    }

    public class PaymentDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? PaidAt { get; set; }
    }
}
