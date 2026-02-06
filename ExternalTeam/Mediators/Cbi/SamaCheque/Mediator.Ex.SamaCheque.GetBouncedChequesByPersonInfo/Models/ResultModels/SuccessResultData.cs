using System;
using System.ComponentModel;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResultModels
{
    public class SuccessResultData : ResultData
    {

        [Description("ليست چك هاي برگشتی")]
        public List<Cheque> Cheques { get; set; }

        [Description("اطلاعات شخص")]
        public RequestPerson Person { get; set; }
        public static ResultData Create(GetBouncedChequesByPersonInfoResult response)
        {
            if (response == null) return null;
            return new SuccessResultData
            {
                Cheques = Cheque.Create(response.Cheques),
                Person = RequestPerson.Create(response.Person),
                RequestDateTime = new PersianDateTimeHelper(Convert.ToDateTime(response.RequestDateTime)).ToString("yyyy/MM/dd HH:mm:ss"),
                RequestInfo = response.RequestInfo
            };
        }
    }
}
