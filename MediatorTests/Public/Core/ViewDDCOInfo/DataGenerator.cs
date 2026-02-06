using Mediator.In.Core.ViewDDCOInfo.Models;
using Xunit;

namespace MediatorTests.Public.Core.ViewDDCOInfo
{
    public class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddEmptyMandateRequestId()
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
        private static RequestModel AddEmptyMandateRequestId()
        {
            return new RequestModel
            {
                EndToEndId = "",
            };
        }
    }
}