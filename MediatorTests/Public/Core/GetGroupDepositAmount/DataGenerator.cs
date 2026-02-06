using Mediator.In.Core.GetGroupDepositAmount.Models;
using Xunit;

namespace MediatorTests.Public.Core.GetGroupDepositAmount
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddNullDepositNumberList(),
                   AddEmptyDepositNumberList()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyDepositNumberList()
        {
            return new RequestModel
            {
                DepositNumbers = new System.Collections.Generic.List<string>() { "", "" }
            };
        }

        private static RequestModel AddNullDepositNumberList()
        {
            return new RequestModel
            {
                DepositNumbers = null
            };
        }

    }
}
