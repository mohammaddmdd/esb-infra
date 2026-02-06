using Mediator.In.Core.LoadLegalCustomerAllRelations.Models;
using Xunit;

namespace MediatorTests.Public.In.Core.LoadLegalCustomerAllRelations
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                return new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddNunNumericCustomerNumber()
                };
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddNunNumericCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "ab1"
            };
        }

    }
}
