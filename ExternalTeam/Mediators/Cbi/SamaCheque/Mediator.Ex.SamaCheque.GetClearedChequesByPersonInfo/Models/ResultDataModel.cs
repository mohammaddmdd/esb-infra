using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Models
{
    public class ResultData
    {
        public string RequestDateTime { get; set; }
        public string RequestInfo { get; set; }
    }

    public class FailedResultData : ResultData
    {
        public static ResultData Set(GetClearedChequesByPersonInfoResult response)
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
        public PersonResult Person { get; set; }
        public List<ChequeResult> Cheques { get; set; }

        public static ResultData Set(GetClearedChequesByPersonInfoResult response)
        {
            if (response == null)
                return null;

            return new SuccessResultData
            {
                RequestDateTime = response.RequestDateTime != null ? new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff") : null,
                RequestInfo = response.RequestInfo,
                Cheques = response.Cheques?.ClearedChequeCustomerModel?.Select(ChequeResult.Set).ToList(),
                Person = PersonResult.Set(response.Person)
            };
        }
    }
}
