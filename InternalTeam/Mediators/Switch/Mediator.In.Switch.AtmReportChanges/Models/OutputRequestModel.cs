using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.Switch.AtmReportChanges.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            return new Dictionary<string, string>
                {
                    {"from", inputRequest.FromDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss", "yyyyMMddHHmmss")},
                    {"to", inputRequest.ToDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss", "yyyyMMddHHmmss")}
                };
        }

        public static void AddHeader(IDispatcherMessage dispatcherMessage, string switchToken, string xsrfToken, string refreshToken, string switchOrigin)
        {
            if (switchToken.Contains("Bearer"))
                switchToken = switchToken.Replace("Bearer ", "");
            string cookie = "accessToken=" + switchToken + "; refreshToken=" + refreshToken + "; XSRF-TOKEN=" + xsrfToken;
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Cookie"))
                dispatcherMessage.RequestHeaders.Add("Cookie", new[] { cookie });
            else
                dispatcherMessage.RequestHeaders["Cookie"] = new[] { cookie };

            if (!dispatcherMessage.RequestHeaders.ContainsKey("X-XSRF-TOKEN"))
                dispatcherMessage.RequestHeaders.Add("X-XSRF-TOKEN", new[] { xsrfToken });
            else
                dispatcherMessage.RequestHeaders["X-XSRF-TOKEN"] = new[] { xsrfToken };

            if (!dispatcherMessage.RequestHeaders.ContainsKey("origin"))
                dispatcherMessage.RequestHeaders.Add("origin", new[] { switchOrigin });
            else
                dispatcherMessage.RequestHeaders["origin"] = new[] { switchOrigin };
        }
    }
}
