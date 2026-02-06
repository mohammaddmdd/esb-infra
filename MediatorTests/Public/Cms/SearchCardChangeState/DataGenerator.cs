using Mediator.In.Cms.SearchCardChangeState.Models;
using Xunit;

namespace MediatorTests.Public.Cms.SearchCardChangeState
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
                   AddEmptyCardNumber(),
                   AddInvalidFromDate(),
                   AddInvalidToDate()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyCardNumber()
        {
            return new RequestModel
            {
                CardNumber = ""
            };
        }

        private static RequestModel AddInvalidFromDate()
        {
            return new RequestModel
            {
                CardNumber = "5022295400002274",
                FromDate = "1401/20/20"
            };
        }

        private static RequestModel AddInvalidToDate()
        {
            return new RequestModel
            {
                CardNumber = "5022295400002274",
                ToDate = "1401/20/20"
            };
        }
    }
}
