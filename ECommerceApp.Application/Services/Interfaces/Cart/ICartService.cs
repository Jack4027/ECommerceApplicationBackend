using ECommerceApp.Application.DTOs;
using ECommerceApp.Application.DTOs.Cart;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Application.Services.Interfaces.Cart
{
    public interface ICartService
    {
        Task<ServiceResponse> SaveCheckoutHistory(IEnumerable<CreateArchive> archives);

        Task<ServiceResponse> Checkout(Checkout checkout);

    }
}
