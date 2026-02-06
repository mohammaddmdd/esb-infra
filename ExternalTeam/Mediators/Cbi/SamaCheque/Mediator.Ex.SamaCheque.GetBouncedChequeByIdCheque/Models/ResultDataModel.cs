using System.Linq;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;


namespace Mediator.Ex.SamaCheque.GetBouncedChequeByIdCheque.Models
{
    public class ResultData
    {
        public string RequestDateTime { get; set; }
        public string RequestInfo { get; set; }
    }

    public class FailedResultData : ResultData
    {
        public static ResultData Set(GetBouncedChequeByIdChequeResult response)
        {
            if (response == null)
                return null;

            return new FailedResultData
            {
                RequestDateTime = response.RequestDateTime != null ? new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff") : null,
                RequestInfo = response.RequestInfo
            };
        }
    }

    public class SuccessResultData : ResultData
    {
        public ChequeResult Cheque { get; set; }
        public List<CustomerResult> Customers { get; set; }

        public static ResultData Set(GetBouncedChequeByIdChequeResult response)
        {
            if (response == null)
                return null;

            return new SuccessResultData
            {
                RequestDateTime = response.RequestDateTime != null ? new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff") : null,
                RequestInfo = response.RequestInfo,
                Cheque = ChequeResult.Set(response.Cheque),
                Customers = response.Customers?.CustomerModel?.Select(CustomerResult.Set).ToList()
            };
        }
    }
}
