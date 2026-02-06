using Mediator.In.Core.CheckIsInGreylistByCustomerNumber.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Core.CheckIsInGreylistByCustomerNumber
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
                   AddNonNumericCustomerNumber()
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

        private static RequestModel AddEmptyCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = ""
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
