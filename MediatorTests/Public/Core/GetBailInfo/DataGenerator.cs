using Mediator.Core.GetBailInfo.Models;
using Xunit;

namespace MediatorTests.Public.Core.GetBailInfo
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
                   AddEmptyNationalCodeAndGuaranteeNoAndCentralBankCode()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyNationalCodeAndGuaranteeNoAndCentralBankCode()
        {
            return new RequestModel
            {
                NationalCode = "",
                GuaranteeNo = "",
                CentralBankCode = ""
            };
        }
    }
}
