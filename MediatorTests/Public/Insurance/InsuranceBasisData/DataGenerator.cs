using Mediator.In.Insurance.InsuranceBasisData.Models;
using Xunit;

namespace MediatorTests.Public.Insurance.InsuranceBasisData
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
                   AddOutOfRangeServiceCode()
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

        private static RequestModel AddOutOfRangeServiceCode()
        {
            return new RequestModel
            {
                ServiceCode = 0
            };
        }
    }
}
