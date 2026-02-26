using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Application.DTOs.Identity
{
    public class CreateUser : BaseModel
    {
        public required string ConfirmPassword { get; set; }
        public required string FullName { get; set; }
    }
}
