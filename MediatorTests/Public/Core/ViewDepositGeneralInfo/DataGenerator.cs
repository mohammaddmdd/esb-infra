using Mediator.In.Core.ViewDepositGeneralInfo.Model;
using Xunit;

namespace MediatorTests.Public.Core.ViewDepositGeneralInfo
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
        private static RequestModel AddEmptyDepositNumber()
        {
            return new RequestModel
            {
                DepositNumber = ""
            };
        }
    }
}
