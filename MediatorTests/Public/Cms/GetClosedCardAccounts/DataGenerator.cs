using Mediator.In.Cms.GetClosedCardAccounts.Models;
using Xunit;

namespace MediatorTests.Public.Cms.GetClosedCardAccounts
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
                   AddEmptyFromDate(),
                   AddEmptyToDate(),
                   AddNotDateFormatFromDate(),
                   AddNotDateFormatToDate()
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
        private static RequestModel AddEmptyFromDate()
        {
            return new RequestModel
            {
                FromDate = "",
                ToDate = "1400/08/12"
            };
        }
        private static RequestModel AddEmptyToDate()
        {
            return new RequestModel
            {
                FromDate = "1400/07/10",
                ToDate = ""
            };
        }
        private static RequestModel AddNotDateFormatFromDate()
        {
            return new RequestModel
            {
                FromDate = "140007/10",
                ToDate = "1400/08/12"
            };
        }
        private static RequestModel AddNotDateFormatToDate()
        {
            return new RequestModel
            {
                FromDate = "1400/07/10",
                ToDate = "14000812"
            };
        }
    }
}
