using Mediator.In.Core.RegisterDDCO.Models;
using Xunit;

namespace MediatorTests.Public.Core.RegisterDDCO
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
                   AddEmptyPurposeCode(),
                   AddEmptyAmount(),
                   AddEmptyRequestCollectionDate(),
                   AddNonNumericAmount(),
                   AddInvalidRequestCollectionDate(),
                   AddInvalidPreNotificationDate()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel();
        }

        private static RequestModel AddEmptyMandateRequestId()
        {
            return new RequestModel
            {
                MandateRequestId = string.Empty,
                PurposeCode = "DD_CLPR",
                Amount = "100",
                RequestCollectionDate = "1401/06/26"
            };
        }

        private static RequestModel AddEmptyPurposeCode()
        {
            return new RequestModel
            {
                MandateRequestId = "14010303057010000006",
                PurposeCode = string.Empty,
                Amount = "100",
                RequestCollectionDate = "1401/06/26"
            };
        }

        private static RequestModel AddEmptyAmount()
        {
            return new RequestModel
            {
                MandateRequestId = "14010303057010000006",
                PurposeCode = "DD_CLPR",
                Amount = string.Empty,
                RequestCollectionDate = "1401/06/26"
            };
        }

        private static RequestModel AddEmptyRequestCollectionDate()
        {
            return new RequestModel
            {
                MandateRequestId = "14010303057010000006",
                PurposeCode = "DD_CLPR",
                Amount = "100",
                RequestCollectionDate = string.Empty
            };
        }

        private static RequestModel AddNonNumericAmount()
        {
            return new RequestModel
            {
                MandateRequestId = "14010303057010000006",
                PurposeCode = "DD_CLPR",
                Amount = "a",
                RequestCollectionDate = "1401/06/26"
            };
        }

        private static RequestModel AddInvalidRequestCollectionDate()
        {
            return new RequestModel
            {
                MandateRequestId = "14010303057010000006",
                PurposeCode = "DD_CLPR",
                Amount = "100",
                RequestCollectionDate = "1401/20/40"
            };
        }

        private static RequestModel AddInvalidPreNotificationDate()
        {
            return new RequestModel
            {
                MandateRequestId = "14010303057010000006",
                PurposeCode = "DD_CLPR",
                Amount = "100",
                RequestCollectionDate = "1401/06/26",
                PreNotificationDate = "1399/20/40"
            };
        }
    }
}
