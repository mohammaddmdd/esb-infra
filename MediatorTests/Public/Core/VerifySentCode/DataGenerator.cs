using Mediator.In.Core.VerifySentCode.Model;
using Xunit;

namespace MediatorTests.Public.Core.VerifySentCode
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
                   AddEmptyMobileNumber(),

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
        private static RequestModel AddEmptyMobileNumber()
        {
            return new RequestModel
            {
                MobileNumber = ""
            };
        }
    }
}
