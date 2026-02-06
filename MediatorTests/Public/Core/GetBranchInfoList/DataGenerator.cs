using Mediator.In.Core.GetBranchInfoList.Models;
using Xunit;

namespace MediatorTests.Public.Core.GetBranchInfoList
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
                   AddEmptyBankCode(),
                   AddNonNumericBankCode()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyBankCode()
        {
            return new RequestModel
            {
                BankCode = ""
            };
        }

        private static RequestModel AddNonNumericBankCode()
        {
            return new RequestModel
            {
                BankCode = "abcd"
            };
        }
    }
}
