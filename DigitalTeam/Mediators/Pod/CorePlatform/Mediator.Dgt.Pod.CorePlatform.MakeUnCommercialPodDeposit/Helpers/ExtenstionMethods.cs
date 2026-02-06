using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Text.RegularExpressions;

namespace Mediator.Dgt.Pod.CorePlatform.MakeUnCommercialPodDeposit.Helpers
{
    public static class ExtenstionMethods
    {
        public static string RemoveIBansIR(this string sheba, ILogger logger)
        {
            try
            {
                Regex regex = new Regex("[i-i r-r I-I R-R]");
                sheba = regex.Replace(sheba, "");
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Error_RemoveIBansIR", ex);
            }
            return sheba;
        }
    }
}
