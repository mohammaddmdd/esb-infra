using System;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sahand.Provisioning.Extensions
{
    public static class CommonExtension
    {
        public static string ConvertToBase64(this string item)
        {
            return !string.IsNullOrWhiteSpace(item) ? Convert.ToBase64String(item.ConvertToBytes()) : string.Empty;
        }
    }
}
