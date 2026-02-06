using Mediator.In.Bi.InquiryCardTransaction.Models;
using Xunit;

namespace MediatorTests.Public.Bi.InquiryCardTransaction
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
                   AddEmptyFromDate(),
                   AddNotDateFormatFromDate(),
                   AddEmptyToDate(),
                   AddNotDateFormatToDate(),
                   AddNotTimeFormatFromTime(),
                   AddNotTimeFormatToTime(),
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
                CardNumber = "",
                FromDate = "1400/04/16",
                ToDate = "1400/04/16",
            };
        }

        private static RequestModel AddEmptyFromDate()
        {
            return new RequestModel
            {
                CardNumber = "5054161011660358",
                FromDate = "",
                ToDate = "1400/04/16",
            };
        }

        private static RequestModel AddNotDateFormatFromDate()
        {
            return new RequestModel
            {
                CardNumber = "5054161011660358",
                FromDate = "140004/16",
                ToDate = "1400/04/16",
            };
        }

        private static RequestModel AddEmptyToDate()
        {
            return new RequestModel
            {
                CardNumber = "5054161011660358",
                FromDate = "1400/04/16",
                ToDate = "",
            };
        }

        private static RequestModel AddNotDateFormatToDate()
        {
            return new RequestModel
            {
                CardNumber = "5054161011660358",
                FromDate = "1400/04/16",
                ToDate = "140004/16",
            };
        }

        private static RequestModel AddNotTimeFormatFromTime()
        {
            return new RequestModel
            {
                CardNumber = "5054161011660358",
                FromDate = "1400/04/06",
                ToDate = "1400/04/16",
                FromTime = "121314"
            };
        }

        private static RequestModel AddNotTimeFormatToTime()
        {
            return new RequestModel
            {
                CardNumber = "5054161011660358",
                FromDate = "1400/04/06",
                ToDate = "1400/04/16",
                FromTime = "12:13:14",
                ToTime = "121314"
            };
        }

    }
}
