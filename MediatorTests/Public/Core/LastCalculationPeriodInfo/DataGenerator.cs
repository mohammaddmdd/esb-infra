using Mediator.In.Core.LastCalculationPeriodInfo.Models;
using Xunit;

namespace MediatorTests.Public.Core.LastCalculationPeriodInfo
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
                   AddEmptyCustomerNumber()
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
                CustomerNumber = ""
            };
        }
    }
}
