using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.SamaCheque.GetMinChequeInfo.Models.SubModels
{
    public class ResultData
    {
        public string RequestDateTime { get; set; }
        public string RequestInfo { get; set; }
    }
    public class SuccessResultData : ResultData
    {
        public bool? IsCleared { get; set; }
        public string ClearDate { get; set; }
        public ChequeResult Cheque { get; set; }

        public static SuccessResultData Create(GetMinimumChequeInfoByIdChequeResultResponse response)
        {
            if (response is null)
                return null;

            return new SuccessResultData
            {
                Cheque = ChequeResult.Create(response),
                ClearDate = response.ClearDate,
                IsCleared = response.IsCleared.ToSafeBool(),
                RequestDateTime = new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff") ,
                RequestInfo = response.RequestInfo,
            };
        }
    }
    public class UnsuccessResultData : ResultData
    {
        public static UnsuccessResultData Create(GetMinimumChequeInfoByIdChequeResultResponse response)
        {
            if (response is null || response.Cheque is null)
                return null;

            return new UnsuccessResultData
            {
                RequestDateTime = new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = response.RequestInfo,
            };
        }
    }
}
