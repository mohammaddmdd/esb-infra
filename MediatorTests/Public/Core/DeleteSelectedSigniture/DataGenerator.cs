using Xunit;
using Mediator.In.Core.DeleteSelectedSigniture.Models;

namespace MediatorTests.Public.Core.DeleteSelectedSigniture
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
                   AddEmptyCustomerNumber(),
                   AddNonNumericCustomerNumber(),
                   AddEmptySignature()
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
        private static RequestModel AddEmptyCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "",
                Signature = "AA"
            };
        }
        private static RequestModel AddNonNumericCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "abcd",
                Signature = "AA"
            };
        }
        private static RequestModel AddEmptySignature()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                Signature = ""
            };
        }
    }
}
