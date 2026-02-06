using Mediator.In.Cms.DeleteCardServiceItem.Models;
using Xunit;

namespace MediatorTests.Public.Cms.DeleteCardServiceItem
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
                   AddEmptyCardServiceId(),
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
                CardNumber = "",
                CardServiceId = 3040534259531,
            };
        }
        private static RequestModel AddEmptyCardServiceId()
        {
            return new RequestModel
            {
                 CardNumber = "5022291000013217",
            };
        }
    }
}