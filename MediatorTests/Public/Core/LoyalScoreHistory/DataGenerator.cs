using System;
using Mediator.In.Core.LoyalScoreHistory.Models;
using Xunit;

namespace MediatorTests.Public.Core.LoyalScoreHistory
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
                   AddEmptyFromDate(),
                   AddNotDateFormatFromDate(),
                   AddEmptyToDate(),
                   AddNotDateFormatToDate(),
                   AddNonNumericPage(),
                   AddNonNumericSize()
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
                CustomerNumber = "",
                FromDate = "1395/01/01",
                ToDate= "1395/04/01",

            };
        }

        private static RequestModel AddEmptyFromDate()
        {
            return new RequestModel
            {
                CustomerNumber = "1234",
                FromDate = "",
                ToDate = "1395/04/01",
            };
        }
        
       private static RequestModel AddNotDateFormatFromDate()
        {
            return new RequestModel
            {
                CustomerNumber = "1234",
                FromDate = "1224",
                ToDate = "1395/04/01",
            };
        }

        private static RequestModel AddEmptyToDate()
        {
            return new RequestModel
            {
                CustomerNumber = "1234",
                FromDate = "1395/04/01",
                ToDate = "",
            };
        }

        private static RequestModel AddNotDateFormatToDate()
        {
            return new RequestModel
            {
                CustomerNumber = "1234",
                FromDate = "1395/04/01",
                ToDate = "123",
            };
        }

        private static RequestModel AddNonNumericPage()
        {
            return new RequestModel
            {
                CustomerNumber = "1234",
                FromDate = "1395/04/01",
                ToDate = "1395/04/01",
                Page="a"
            };
        }
        
        private static RequestModel AddNonNumericSize()
        {
            return new RequestModel
            {
                CustomerNumber = "1234",
                FromDate = "1395/04/01",
                ToDate = "1395/04/01",
                Page = "1",
                Size = "a"
            };
        }
    }
}
