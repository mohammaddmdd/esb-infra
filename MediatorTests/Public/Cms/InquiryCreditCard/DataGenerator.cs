using Mediator.Cms.InquiryCreditCard.Models;
using Xunit;

namespace MediatorTests.Public.Cms.InquiryCreditCard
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
                   AddEmptyCustomerNumber(),
                   AddEmptyCardAccountGrupCodeAndCardAccountGrupCode()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "",
                CardAccountGroupCode = "1",
            };
        }

        private static RequestModel AddEmptyCardAccountGrupCodeAndCardAccountGrupCode()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                CardAccountGrupCode = "",
                CardAccountGroupCode = ""
            };
        }
    }
}
