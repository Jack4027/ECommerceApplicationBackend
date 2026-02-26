using ECommerceApp.Application.Services.Interfaces.Logging;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Infrastructure.Services
{
    public class SerilogLoggerAdapter<T>(ILogger<T> logger) : IAppLogger<T>
    {
        public void LogError(Exception ex, string message) => logger.LogError(message);

        public void LogInformation(string message) => logger.LogInformation(message);
        public void LogWarning(string message) => logger.LogWarning(message);
    }
}
