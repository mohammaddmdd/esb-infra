using Mediator.In.Bi.AccountValidationPas.Models;
using Xunit;

namespace MediatorTests.Public.Bi.AccountValidationPas
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddEmptyDepositNumbers(),
                   AddEmptyFromDate(),
                   AddEmptyToDate(),
                   AddNotDateFormatFromDate(),
                   AddNotDateFormatToDate()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyDepositNumbers()
        {
            return new RequestModel
            {
                DepositNumbers = null ,   
                ToDate = "1400/01/01",
                FromDate = "1400/02/01"
            };
        }
        private static RequestModel AddEmptyFromDate()
        {
            return new RequestModel
            {
                DepositNumbers = null,
                FromDate = "",
                ToDate = "1400/01/01"
            };
        }
        private static RequestModel AddEmptyToDate()
        {
            return new RequestModel
            {
                DepositNumbers = null,
                FromDate = "1400/01/01",
                ToDate = ""
            };
        }
        private static RequestModel AddNotDateFormatFromDate()
        {
            return new RequestModel
            {
                DepositNumbers = null,
                FromDate = "140001/01",
                ToDate = "1400/01/01"
            };
        }
        private static RequestModel AddNotDateFormatToDate()
        {
            return new RequestModel
            {
                DepositNumbers = null,
                FromDate = "1400/01/01",
                ToDate = "140001/01"
            };
        }
    }
}
