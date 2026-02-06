using System;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResultModels
{
    public class UnsuccessResultData : ResultData
    {

        public static ResultData Create(GetBouncedChequesByPersonInfoResult response)
        {

            if (response == null) return null;
            return new UnsuccessResultData
            {
                RequestDateTime = new PersianDateTimeHelper(Convert.ToDateTime(response.RequestDateTime)).ToString("yyyy/MM/dd HH:mm:ss"),
                RequestInfo = response.RequestInfo
            };
        }
    }
}
