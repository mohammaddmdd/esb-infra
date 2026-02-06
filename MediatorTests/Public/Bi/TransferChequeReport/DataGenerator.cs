using Mediator.In.Bi.TransferChequeReport.Models;
using Xunit;

namespace MediatorTests.Public.Bi.TransferChequeReport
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
                   AddEmptyDepositNumber(),
                   AddInvalidDateFormatChequeDateFrom(),
                   AddInvalidDateFormatChequeDateTo(),
                   AddInvalidDateFormatDepositDateFrom(),
                   AddInvalidDateFormatDepositDateTo(),
                   AddNonNumericAmountFrom(),
                   AddNonNumericAmountTo(),
                   AddNonNumericChequeState()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyDepositNumber()
        {
            return new RequestModel
            {
                DepositNumber = ""
            };
        }

        private static RequestModel AddInvalidDateFormatChequeDateFrom()
        {
            return new RequestModel
            {
                DepositNumber = "1.1515.10645.1",
                ChequeDateFrom = "140012/15"
            };
        }

        private static RequestModel AddInvalidDateFormatChequeDateTo()
        {
            return new RequestModel
            {
                DepositNumber = "1.1515.10645.1",
                ChequeDateTo = "140012/15"
            };
        }

        private static RequestModel AddInvalidDateFormatDepositDateFrom()
        {
            return new RequestModel
            {
                DepositNumber = "1.1515.10645.1",
                DepositDateFrom = "140012/15"
            };
        }

        private static RequestModel AddInvalidDateFormatDepositDateTo()
        {
            return new RequestModel
            {
                DepositNumber = "1.1515.10645.1",
                DepositDateTo = "140012/15"
            };
        }

        private static RequestModel AddNonNumericAmountFrom()
        {
            return new RequestModel
            {
                DepositNumber = "1.1515.10645.1",
                AmountFrom = "a"
            };
        }

        private static RequestModel AddNonNumericAmountTo()
        {
            return new RequestModel
            {
                DepositNumber = "1.1515.10645.1",
                AmountTo = "a"
            };
        }

        private static RequestModel AddNonNumericChequeState()
        {
            return new RequestModel
            {
                DepositNumber = "1.1515.10645.1",
                ChequeState = "a"
            };
        }
    }
}
