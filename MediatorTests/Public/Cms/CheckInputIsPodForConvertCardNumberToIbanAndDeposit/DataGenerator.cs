using Mediator.In.Cms.CheckInputIsPodForConvertCardNumberToIbanAndDeposit.Models;
using Xunit;

namespace MediatorTests.Public.Cms.CheckInputIsPodForConvertCardNumberToIbanAndDeposit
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
                   AddNonNumericCardNumber()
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

        private static RequestModel AddEmptyCardNumber()
        {
            return new RequestModel
            {
                CardNumber = ""
            };
        }

        private static RequestModel AddNonNumericCardNumber()
        {
            return new RequestModel
            {
                CardNumber = "abc"
            };
        }
    }
}