using Mediator.In.ModernBanking.GetPublicDepositByNumber.Models;
using Xunit;

namespace MediatorTests.Public.ModernBanking.GetPublicDepositByNumber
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
                DepositNumber =  "1.10.2020.15"
            };
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }

        private static RequestModel AddEmptyDepositNumber()
        {
            return new RequestModel
            {
                DepositNumber = string.Empty
            };
        }
    }
}
