using System;
using Mediator.In.Core.SearchPayaDetails.Models;
using Xunit;

namespace MediatorTests.Public.Core.SearchPayaDetails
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
                   AddNonNumericFirstResult(),
                   AddNonNumericMaxResult(),
                   AddInvalidRequestFromDate(),
                   AddInvalidRequestToDate(),
                   AddInvalidFromTransactionDate(),
                   AddInvalidToTransactionDate()
                 };
                return data;
            }
        }
        private static RequestModel AddNonNumericToAmount()
        {
            return new RequestModel
            {
                ToAmount = "AAA",
            };
        }
        private static RequestModel AddNonNumericFromAmount()
        {
            return new RequestModel
            {
                FromAmount = "AAA"
            };
        }
        private static RequestModel AddNonNumericFirstResult()
        {
            return new RequestModel
            {
                FirstResult = "AAA"
            };
        }
        private static RequestModel AddNonNumericMaxResult()
        {
            return new RequestModel
            {
                MaxResult = "AAA"
            };
        }
        private static RequestModel AddInvalidRequestFromDate()
        {
            return new RequestModel
            {
                FromDate = "14007/503"
            };
        }
        private static RequestModel AddInvalidRequestToDate()
        {
            return new RequestModel
            {
                ToDate = "14007/503"
            };
        }
        private static RequestModel AddInvalidFromTransactionDate()
        {
            return new RequestModel
            {
                FromTransactionDate = "14007/503"
            };
        }
        private static RequestModel AddInvalidToTransactionDate()
        {
            return new RequestModel
            {
                ToTransactionDate = "14007/503"
            };
        }
    }
}
