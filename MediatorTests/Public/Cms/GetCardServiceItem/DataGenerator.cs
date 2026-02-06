using Mediator.In.Cms.GetCardServiceItem.Models;
using Xunit;

namespace MediatorTests.Public.Cms.GetCardServiceItem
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
    }
}
