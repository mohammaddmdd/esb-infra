using Mediator.In.Core.SearchLoanTypebyCode.Models;
using Xunit;

namespace MediatorTests.Public.Core.SearchLoanTypebyCode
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
                   AddEmptyLoanTypeCode(),
                   AddNonNumericLoanTypeCode()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyLoanTypeCode()
        {
            return new RequestModel
            {
                LoanTypeCode = ""
            };
        }

        private static RequestModel AddNonNumericLoanTypeCode()
        {
            return new RequestModel
            {
                LoanTypeCode = "abcd"
            };
        }
    }
}
