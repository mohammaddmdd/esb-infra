 
using  Mediator.In.Core.SearchNewProof.Models;
using Xunit;

namespace MediatorTests.Public.Core.SearchNewProof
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
                   AddEmptyCustomerNumberAndNationalCode(),
                   AddNotNumericCustomerNumber(),
                   AddNotNumericNationalCode(),
                   AddEmptyNewProofTypeCode()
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
        private static RequestModel AddEmptyCustomerNumberAndNationalCode()
        {
            return new RequestModel
            {
                CustomerNumber = "",
                NationalCode="",
                NewProofTypeCode = "1234"
            };
        }
        
        private static RequestModel AddNotNumericCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "gg",
                NewProofTypeCode = "1234"
            };
        }
        private static RequestModel AddNotNumericNationalCode()
        {
            return new RequestModel
            {
                NationalCode = "gg",
                NewProofTypeCode = "1234"
            };
        }
        
        private static RequestModel AddEmptyNewProofTypeCode()
        {
            return new RequestModel
            {
                CustomerNumber = "31",
                NewProofTypeCode = ""
            };
        }
    }
}