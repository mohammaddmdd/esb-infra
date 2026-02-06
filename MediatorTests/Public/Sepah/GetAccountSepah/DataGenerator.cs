using Mediator.In.Sepah.GetAccountSepah.Models;
using Xunit;

namespace MediatorTests.Public.Sepah.GetAccountSepah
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
                   AddEmptyAccountNumber()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyAccountNumber()
        {
            return new RequestModel
            {
                AccountNumber = ""
            };
        }
    }
}
