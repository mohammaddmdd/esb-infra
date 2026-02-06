using System;
using Mediator.In.Core.ModifyMandateInfo.Models;
using Xunit;

namespace MediatorTests.Public.Core.ModifyMandateInfo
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
                   AddEmptyTransactionId(),
                   AddEmptyOldMandateRequestId(),
                   AddNotDateFormatFromDate(),
                   AddNotDateFormatToDate(),
                   AddNotDateFormatReferredDocDate()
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
        private static RequestModel AddEmptyTransactionId()
        {
            return new RequestModel
            {
                TransactionId = "",
                OldMandateRequestId = "0009875553"
            };
        }

        private static RequestModel AddEmptyOldMandateRequestId()
        {
            return new RequestModel
            {
                TransactionId = "1444444444444",
                OldMandateRequestId = ""
            };
        }
        
       private static RequestModel AddNotDateFormatFromDate()
        {
            return new RequestModel
            {
                TransactionId = "1444444444444",
                OldMandateRequestId = "0009875553",
                FromDate = "1224"
            };
        }

        private static RequestModel AddNotDateFormatToDate()
        {
            return new RequestModel
            {
                TransactionId = "1444444444444",
                OldMandateRequestId = "0009875553",
                ToDate = "1224"
            };
        }

        private static RequestModel AddNotDateFormatReferredDocDate()
        {
            return new RequestModel
            {
                TransactionId = "1444444444444",
                OldMandateRequestId = "0009875553",
                ReferredDocDate = "1224"
            };
        }

    }
}
