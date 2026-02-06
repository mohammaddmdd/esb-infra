using Mediator.In.Cms.SearchAccountsOfCardChange.Models;
using Xunit;

namespace MediatorTests.Public.Cms.SearchAccountsOfCardChange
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
                   AddEmptyCardNumber(),
                   AddWrongFromDateFormat(),
                   AddWrongToDateFormat()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyCardNumber()
        {
            return new RequestModel
            {
                CardNumber = ""
            };
        }

        private static RequestModel AddWrongFromDateFormat()
        {
            return new RequestModel
            {
                CardNumber = "5022296200009930",
                FromDate="14526"
            };
        }

        private static RequestModel AddWrongToDateFormat()
        {
            return new RequestModel
            {
                CardNumber = "5022296200009930",
                ToDate = "14526"
            };
        }

    }
}
