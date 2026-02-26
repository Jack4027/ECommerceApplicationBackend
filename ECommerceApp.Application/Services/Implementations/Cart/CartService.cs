using AutoMapper;
using ECommerceApp.Application.DTOs;
using ECommerceApp.Application.DTOs.Cart;
using ECommerceApp.Application.Services.Interfaces.Cart;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Entities.Cart;
using ECommerceApp.Domain.Services.Interfaces;
using ECommerceApp.Domain.Services.Interfaces.Cart;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Application.Services.Implementations.Cart
{
    public class CartService(ICart cartInterface, IMapper mapper, IGeneric<Product> productInterface,
        IPaymentMethodService paymentMethodService, IPaymentService paymentService) : ICartService
    {
        public async Task<ServiceResponse> Checkout(Checkout checkout)
        {
            var (products, totalAmount) = await GetTotalAmount(checkout.Carts);
            var paymentMethods = await paymentMethodService.GetPaymentMethods();
            var selectedPaymentMethod = paymentMethods.FirstOrDefault(p => p.Id == checkout.PaymentMethodId);


            if(selectedPaymentMethod != null)
            {
                return await paymentService.Pay(totalAmount, products, checkout.Carts);
            }
            return new ServiceResponse(false, "Invalid payment method");
        }

        public async Task<ServiceResponse> SaveCheckoutHistory(IEnumerable<CreateArchive> archives)
        {
            var mappedData = mapper.Map<IEnumerable<Archive>>(archives);

            var result = await cartInterface.SaveCheckoutHistory(mappedData);

            return result > 0 ? new ServiceResponse(true, "Checkout achieved") :
                new ServiceResponse(false, "Error occurred in saving");
        }

        private async Task<(IEnumerable<Product>, decimal)> GetTotalAmount(IEnumerable<ProcessCart> carts)
        {
            if (!carts.Any())
            {
                return ([], 0);
            }
            var products = await productInterface.GetAllAsync();

            if (!products.Any())
            {
                return ([], 0);

            }

            var cartProducts = carts
                .Select(cartItem => products.FirstOrDefault(p => p.Id == cartItem.ProductId))
                .Where(product => product != null)
                .ToList();

            var totalAmount = carts
                .Where(cartItem => cartProducts.Any(productInterface => productInterface.Id == cartItem.ProductId))
                .Sum(cartItem => cartItem.Quantity * cartProducts.First(productInterface => productInterface.Id == cartItem.ProductId)!.Price);
            return (cartProducts!, totalAmount);
 ;       }
    }
}
