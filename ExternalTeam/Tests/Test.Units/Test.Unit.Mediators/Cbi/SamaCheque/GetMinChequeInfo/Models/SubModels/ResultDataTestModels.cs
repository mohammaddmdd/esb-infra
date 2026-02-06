
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models.SubModels
{
    public class ResultDataTest
    {
        public string RequestDateTime { get; set; }
        public string RequestInfo { get; set; }
    }
    public class SuccessResultDataTest : ResultDataTest
    {
        public bool? IsCleared { get; set; }
        public string ClearDate { get; set; }
        public ChequeResultTest Cheque { get; set; }

        public static SuccessResultDataTest Create(GetMinimumChequeInfoByIdChequeResultTest response)
        {
            if (response is null )
                return null;

            return new SuccessResultDataTest
            {
                Cheque = ChequeResultTest.Create(response),
                ClearDate = response.ClearDate,
                IsCleared = response.IsCleared,
                RequestDateTime = new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = response.RequestInfo,
            };
        }
    }
    public class UnsuccessResultDataTest : ResultDataTest
    {
        public static UnsuccessResultDataTest Create(GetMinimumChequeInfoByIdChequeResultTest response)
        {
            if (response is null || response.Cheque is null)
                return null;

            return new UnsuccessResultDataTest
            {
                RequestDateTime = new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = response.RequestInfo,
            };
        }
    }
}
