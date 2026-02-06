using Mediator.In.Core.SearchHoldersChequeState.Models;
using Xunit;

namespace MediatorTests.Public.Core.SearchHoldersChequeState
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
                   AddEmptyNationalCode(),
                   AddNonNumericNationalCode()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyNationalCode()
        {
            return new RequestModel
            {
                NationalCode = ""
            };
        }

        private static RequestModel AddNonNumericNationalCode()
        {
            return new RequestModel
            {
                NationalCode = "abcd"
            };
        }
    }
}
