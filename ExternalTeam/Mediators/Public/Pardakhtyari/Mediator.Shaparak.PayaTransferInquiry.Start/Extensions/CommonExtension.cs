using System;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Shaparak.PayaTransferInquiry.Start.Extensions
{
    public static class CommonExtension
    {
        public static DateTime? ToMiliSecond(this string dateTime)
        {
            if (string.IsNullOrWhiteSpace(dateTime))
                return null;
            return new DateTime(1970, 1, 1).AddMilliseconds(dateTime.ToSafeDouble()).ToLocalTime();
        }
    }
}
