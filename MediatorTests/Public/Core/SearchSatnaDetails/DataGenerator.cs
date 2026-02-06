using Mediator.In.Core.SearchSatnaDetails.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Core.SearchSatnaDetails
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddNonNumericToAmount(),
                   AddNonNumericFromAmount(),
                   AddInvalidRequestFromDate(),
                   AddInvalidRequestToDate()
                 };
                return data;
            }
        }
        private static RequestModel AddNonNumericToAmount()
        {
            return new RequestModel
            {
                ToAmount = "AA",
            };
        }
        private static RequestModel AddNonNumericFromAmount()
        {
            return new RequestModel
            {
                FromAmount = "AA"
            };
        }
        private static RequestModel AddInvalidRequestFromDate()
        {
            return new RequestModel
            {
                RequestFromDate = "14005/503"
            };
        }
        private static RequestModel AddInvalidRequestToDate()
        {
            return new RequestModel
            {
                RequestToDate = "14005/503"
            };
        }
    }
}
