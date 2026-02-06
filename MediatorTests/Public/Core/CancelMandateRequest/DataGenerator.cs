using System;
using Mediator.In.Core.CancelMandateRequest.Models;
using Xunit;

namespace MediatorTests.Public.Core.CancelMandateRequest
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
                   AddEmptyMandateRequestId(),
                   AddEmptyCancelReason(),
                   AddEmptyTransactionId(),
                   AddInvalidTransactionId()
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
        private static RequestModel AddEmptyMandateRequestId()
        {
            return new RequestModel
            {
                MandateRequestId = "",
                CancelReason = "1000",
                TransactionId = "123"
            };
        }
        private static RequestModel AddEmptyCancelReason()
        {
            return new RequestModel
            {
                MandateRequestId = "1000",
                CancelReason = "",
                TransactionId="123"
            };
        }
        private static RequestModel AddEmptyTransactionId()
        {
            return new RequestModel
            {
                MandateRequestId = "1000",
                CancelReason = "123",
                TransactionId = "",
            };
        }
        private static RequestModel AddInvalidTransactionId()
        {
            return new RequestModel
            {
                MandateRequestId = "1000",
                CancelReason = "123",
                TransactionId = "123",
            };
        }

    }
}
