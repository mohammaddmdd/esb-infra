using Mediator.In.ModernBanking.DepositIbanInfo.Models;
using Xunit;

namespace MediatorTests.Public.ModernBanking.DepositIbanInfo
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
                   AddEmptyIban(),
                   AddNonNumericAmount()
                };
                return data;
            }
        }

        public static TheoryData<RequestModel> ExceptionInFlowForHeader
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddModel(),
                };
                return data;
            }
        }

        private static RequestModel AddModel()
        {
            return new RequestModel
            {
                Iban = "IR310570000115100010220601",
                Amount = "1000"
            };
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }

        private static RequestModel AddEmptyIban()
        {
            return new RequestModel
            {
                Iban = string.Empty

            };
        }
        private static RequestModel AddNonNumericAmount()
        {
            return new RequestModel
            {
                Iban = "IR310570000115100010220601",
                Amount="a"

            };
        }
    }
}
