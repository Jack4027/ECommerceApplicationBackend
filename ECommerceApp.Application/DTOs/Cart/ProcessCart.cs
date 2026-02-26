using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Application.DTOs.Cart
{
    public class ProcessCart
    {
        public Guid ProductId { get; set; }

        public int Quantity { get; set; }
    }
}
