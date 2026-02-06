using Mediator.In.ModernBanking.InquiryBrokerDepositNumber.Request.Models;
using Xunit;

namespace MediatorTests.Public.ModernBanking.InquiryBrokerDepositNumber.Request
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
                 };
                return data;
            }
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
                Iban = "",
                BrokerId = 1
            };
        }
    }
}
