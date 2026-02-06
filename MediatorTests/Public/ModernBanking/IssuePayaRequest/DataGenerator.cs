using Mediator.In.ModernBanking.IssuePayaRequest.Models;
using Xunit;

namespace MediatorTests.Public.ModernBanking.IssuePayaRequest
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
                   AddNonNumericAmount(),
                   AddNonNumericCentralBankTransferDetailType(),
                   AddEmptySourceDepositNumber(),
                   AddEmptyDestDepositNumber(),
                   AddEmptyCurrencyIsoCode(),
                   AddEmptyTransactionId(),
                   AddInvalidTransactionId()
                };
                return data;
            }
        }
        public static TheoryData<RequestModel> ExceptionInFlowForHeader
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddModel(),
                };
                return data;
            }
        }
        private static RequestModel AddModel()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = "C5222-Ebcf7ec375bc242bfa1367678a6ecf13c-2724",
                CurrencyIsoCode = "123"
            };
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }
        private static RequestModel AddNonNumericAmount()
        {
            return new RequestModel
            {
                CurrencyIsoCode = "123",
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = "C5222-Ebcf7ec375bc242bfa1367678a6ecf13c-2724",
                Amount = "a"
            };
        }
        private static RequestModel AddNonNumericCentralBankTransferDetailType()
        {
            return new RequestModel
            {
                CurrencyIsoCode = "123",
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                CentralBankTransferDetailType = "a",
                TransactionId = "C5222-Ebcf7ec375bc242bfa1367678a6ecf13c-2724",

            };
        }
        private static RequestModel AddEmptyTransactionId()
        {
            return new RequestModel
            {
                CurrencyIsoCode = "123",
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = string.Empty
            };
        }
        private static RequestModel AddInvalidTransactionId()
        {
            return new RequestModel
            {
                CurrencyIsoCode = "123",
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = "1234"
            };
        }
        private static RequestModel AddEmptyCurrencyIsoCode()
        {
            return new RequestModel
            {
                CurrencyIsoCode = "",
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = "1234"
            };
        }
        private static RequestModel AddEmptySourceDepositNumber()
        {
            return new RequestModel
            {
                CurrencyIsoCode = "123",
                SourceDepositNumber = "",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = "1234"
            };
        }
        private static RequestModel AddEmptyDestDepositNumber()
        {
            return new RequestModel
            {
                CurrencyIsoCode = "123",
                SourceDepositNumber = "317.9050.996379.1",
                DestDepositNumber = "",
                TransactionId = "1234"
            };
        }
    }
}