using Mediator.In.Insurance.InsurerData.Models;
using Xunit;

namespace MediatorTests.Public.Insurance.InsurerData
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
                ServiceCode = 7
            };
        }
    }
}
