using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerceApp.Domain.Entities.Cart
{
    public class Archive
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ProductId { get; set; }

        public int Quantity { get; set; }

        public Guid UserId { get; set; }

        public DateTime CreatedData { get; set; } = DateTime.Now;
    }
}
