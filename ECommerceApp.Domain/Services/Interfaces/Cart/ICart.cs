using ECommerceApp.Domain.Entities.Cart;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Domain.Services.Interfaces.Cart
{
    public interface ICart
    {
        Task<int> SaveCheckoutHistory(IEnumerable<Archive> checkouts);
    }
}
