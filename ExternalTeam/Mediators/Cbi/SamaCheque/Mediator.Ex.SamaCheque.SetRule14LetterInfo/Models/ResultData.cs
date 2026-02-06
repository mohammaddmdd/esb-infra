using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.SetRule14LetterInfo.Models
{
    public class ResultData
    {
        public string RequestDateTime { get; set; }
        public string RequestInfo { get; set; }
    }

    public class SuccessResultData : ResultData
    {
        public bool ReturnValue { get; set; }
        internal static ResultData Create(SetRule14LetterInfoResult setRule)
        {
            return new SuccessResultData
            {
                RequestDateTime = new PersianDateTimeHelper(setRule.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = setRule.RequestInfo,
                ReturnValue = setRule.ReturnValue
            };
        }
    }

    public class UnsuccessResultData : ResultData
    {
        internal static ResultData Create(SetRule14LetterInfoResult setRule)
        {
            return new UnsuccessResultData
            {
                RequestDateTime = new PersianDateTimeHelper(setRule.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = setRule.RequestInfo
            };
        }
    }
}
