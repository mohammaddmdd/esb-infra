using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.DoClear.Models
{
    public class ResultData
    {
        public string RequestDateTime { get; set; }
        public string RequestInfo { get; set; }
    }

    public class FailedResultData : ResultData
    {
        public static ResultData Set(DoClearResult response)
        {
            if (response == null)
                return null;

            return new FailedResultData
            {
                RequestDateTime = new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = response.RequestInfo
            };
        }
    }

    public class SuccessResultData : ResultData
    {
        public bool ReturnValue { get; set; }

        public static ResultData Set(DoClearResult response)
        {
            if (response == null)
                return null;

            return new SuccessResultData
            {
                RequestDateTime = new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = response.RequestInfo,
                ReturnValue = response.ReturnValue
            };
        }
    }
}
