using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Result.Helpers
{
    public static class ExtensionMethods
    {
        public static bool IsPod(this string destinationIban, int startIndex, int length, string podIbanPart, ILogger logger)
        {
            var result = false;

            try
            {
                var destinationPodPart = destinationIban.Substring(startIndex, length);
                if (destinationPodPart == podIbanPart)
                    result = true;
            }
            catch (Exception ex)
            {
                result = false;
                logger.MediatorInFlowCatch("Error_CheckIsPodIban", ex);
            }

            return result;
        }
    }
}