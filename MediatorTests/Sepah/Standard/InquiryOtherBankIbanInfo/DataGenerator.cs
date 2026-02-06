using System;
using System.Collections.Generic;
using System.Text;
using Mediator.InquiryOtherBankIbanInfo;
using Xunit;

namespace MediatorTests.Sepah.Standard.InquiryOtherBankIbanInfo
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
                   AddEmptyIban(),
                   AddOutOfRangePaymentId()
                };
                return data;
            }
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }
        private static RequestModel AddEmptyIban()
        {
            return new RequestModel
            {
                Iban = ""
            };
        }
        private static RequestModel AddOutOfRangePaymentId()
        {
            return new RequestModel
            {
                PaymentId = "12312312312312312312312312312312"
            };
        }
    }
}
