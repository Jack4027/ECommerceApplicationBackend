using ECommerceApp.Application.DTOs.Cart;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Application.Services.Interfaces.Cart
{
    public interface IPaymentMethodService
    {
        Task<IEnumerable<GetPaymentMethod>> GetPaymentMethods();
    }
}
