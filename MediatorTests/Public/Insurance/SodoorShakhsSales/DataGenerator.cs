using Mediator.In.Insurance.SodoorShakhsSales.Models;
using Xunit;

namespace MediatorTests.Public.Insurance.SodoorShakhsSales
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
                   AddEmptyId(),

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
        private static RequestModel AddEmptyId()
        {
            return new RequestModel
            {
               Id=""
            };
        }
    }
}
