using Mediator.In.Bi.GetPersonnelInfo.Models;
using Xunit;

namespace MediatorTests.Public.Bi.GetPersonnelInfo
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddNonNumericNationalCode(),
                };
                return data;
            }
        }

        private static RequestModel AddNonNumericNationalCode()
        {
            return new RequestModel
            {
                NationalCode = "a"
            };
        }
    }
}
