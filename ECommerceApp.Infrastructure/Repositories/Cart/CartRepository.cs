using ECommerceApp.Domain.Entities.Cart;
using ECommerceApp.Domain.Services.Interfaces.Cart;
using ECommerceApp.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Infrastructure.Repositories.Cart
{
    public class CartRepository(AppDbContext context) : ICart
    {
        public async Task<int> SaveCheckoutHistory(IEnumerable<Archive> checkouts)
        {
            context.CheckoutArchives.AddRange(checkouts);
            return await context.SaveChangesAsync();
        }
    }
}
