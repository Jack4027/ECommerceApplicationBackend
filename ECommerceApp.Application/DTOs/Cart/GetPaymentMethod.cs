using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Application.DTOs.Cart
{
    public class GetPaymentMethod
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }

    }
}
