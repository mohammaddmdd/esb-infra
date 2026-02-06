using Mediator.In.ModernBanking.InquiryBrokerDepositNumber.Models;
using Xunit;

namespace MediatorTests.Public.ModernBanking.InquiryBrokerDepositNumber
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
                   AddEmptyDepositNumber()
                 };
                return data;
            }
        }
        private static RequestModel AddEmptyDepositNumber()
        {
            return new RequestModel
            {
                DepositNumber = "",
                BrokerId = 777
            };
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }
    }
}
