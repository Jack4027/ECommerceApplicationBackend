using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Application.DTOs
{
    public record LoginResponse(bool Success = false, string Message = null!, string Token = null!, string RefreshToken = null!);
}
