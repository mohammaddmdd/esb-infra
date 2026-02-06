using Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Helpers
{
    public static class ExtensionMethods
    {
        public static long? ConvertStringToLong(this decimal? digit)
        {
            long? longPart = null;
            try
            {
            if (!digit.HasValue)
                    longPart = null;
                else
                    longPart = (long)decimal.Truncate(digit.Value);

            }
            catch (Exception ex)
            {
                longPart = null;
                throw new MediatorException("** ExtensionMethods: CANNOT CONVERT DECIMAL TO LONG -- " + ex.Message, (int)RsCodeTypes.UnknownError);
            }

            return longPart;
        }

    }
}
