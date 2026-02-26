using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Application.DTOs
{
    public record ServiceResponse(bool Success = false, string Message = null);
}
