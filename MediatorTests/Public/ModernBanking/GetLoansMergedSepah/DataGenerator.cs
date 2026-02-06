using Mediator.In.ModernBanking.GetLoansMergedSepah.Models;
using Xunit;

namespace MediatorTests.Public.ModernBanking.GetLoansMergedSepah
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
                 };
                return data;
            }
        }
        public static TheoryData<RequestModel> ExceptionInFlowForHeader
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddModel(),
                };
                return data;
            }
        }
        private static RequestModel AddModel()
        {
            return new RequestModel
            {
                BankCode = 777
            };
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }
    }
}
