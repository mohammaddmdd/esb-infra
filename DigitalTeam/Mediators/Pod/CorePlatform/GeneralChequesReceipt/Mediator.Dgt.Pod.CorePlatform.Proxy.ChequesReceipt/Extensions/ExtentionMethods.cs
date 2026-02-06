using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Dgt.Pod.CorePlatform.Proxy.ChequesReceipt.Extensions
{
    public static class ExtentionMethods
    {
        public static bool? IsPod(this string Iban, int startIndex, int length, string podIbanPart, ILogger logger)
        {
            bool? result = null;

            try
            {
                var PodPart = Iban.Substring(startIndex, length);
                if (PodPart == podIbanPart)
                    result = true;
                else
                    result = false;
            }
            catch (Exception ex)
            {
                result = null;
                logger.MediatorInFlowCatch("Error_CheckIsPodIban", ex);
            }

            return result;
        }

    }
}
