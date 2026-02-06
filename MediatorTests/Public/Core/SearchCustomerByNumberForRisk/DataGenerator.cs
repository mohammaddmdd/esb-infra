using Mediator.In.Core.SearchCustomerByNumberForRisk.Models;
using System;
using Xunit;

namespace MediatorTests.Public.Core.SearchCustomerByNumberForRisk
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowDataWithRequestModel
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddEmptyCustomerNumber(),
                  AddNonNumericCustomerNumber()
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
               CustomerNumber = String.Empty
            };
        }
        private static RequestModel AddNonNumericCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "a"
            };
        }
        
    }
}
