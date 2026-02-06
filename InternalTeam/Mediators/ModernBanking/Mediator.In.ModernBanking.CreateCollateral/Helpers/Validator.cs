using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Globalization;

namespace Mediator.In.ModernBanking.CreateCollateral.Helpers
{
    public static class Validator
    {
        public static void ValidateToken(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
            {
                throw new MediatorException("Invalid Token", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, ParamName = "AccessToken", ParamPath = "Header" } });
            }
            else
            {
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].GetValue(0).ToString() };
            }
        }

        public static string ToGregorianDateString(this string date)
        {
            var dateParams = date.Split("/");
            var year = int.Parse(dateParams[0]);
            var month = int.Parse(dateParams[1]);
            var day = int.Parse(dateParams[2]);
            var dateTime = new DateTime(year, month, day, new PersianCalendar());
            return dateTime.ToString("yyyy-MM-dd");
        }
    }
}
