using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerceApp.Application.DTOs.Cart
{
    public class Checkout
    {
        [Required]
        public required Guid PaymentMethodId { get; set; }

        [Required]
        public required IEnumerable<ProcessCart> Carts { get; set; }
    }
}
