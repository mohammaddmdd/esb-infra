using Google.Protobuf.WellKnownTypes;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.SSO.GetUserLoginLog.Helpers
{
    public static class Helper
    {
        public static void GetAuthorization(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.Where(x => x.Key.Contains("AccessToken", System.StringComparison.OrdinalIgnoreCase)).AnyNotNull())
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders.Where(key => key.Key.Contains("AccessToken", System.StringComparison.OrdinalIgnoreCase)).FirstOrDefault().Value.FirstOrDefault() };

        }

        
        public static long ToUnixTimestamp(this string date)
        {
            try
            {
                var GregorianDate = DateTime.Parse(date);
                return ((DateTimeOffset)GregorianDate).ToUnixTimeMilliseconds();

            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public static string UnixTimeStampToDateTime(this long unixTimeStamp)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            return dateTime.AddMilliseconds(unixTimeStamp).ToLocalTime().ToString("yyyy/MM/dd HH:mm:ss.fff");
             
        }

    }
}
