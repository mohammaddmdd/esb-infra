using Mediator.In.ModernBanking.TransferMoney.Models;
using Xunit;

namespace MediatorTests.Public.ModernBanking.TransferMoney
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
                   AddEmptySourceDepositNumber(),
                   AddEmptyDestDepositNumber(),
                   AddEmptyAmount(),
                   AddNonNumericAmount(),
                   AddNonNumericMaxRetryIfFailed(),
                   AddEmptyTransactionId(),
                   AddInvalidTransactionId(),
                   AddEmptyCurrencyIsoCode(),
                   AddInvalidTransferDate()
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
                Amount = "10",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel();
        }

        private static RequestModel AddEmptySourceDepositNumber()
        {
            return new RequestModel
            {
                SourceDepositNumber = string.Empty,
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = "C5222-Ebcf7ec375bc242bfa1367678a6ecf13c-2724",
                Amount = "10",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddEmptyDestDepositNumber()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = string.Empty,
                TransactionId = "C5222-Ebcf7ec375bc242bfa1367678a6ecf13c-2724",
                Amount = "10",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddEmptyAmount()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = "C5222-Ebcf7ec375bc242bfa1367678a6ecf13c-2724",
                Amount = "",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddNonNumericAmount()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = "C5222-Ebcf7ec375bc242bfa1367678a6ecf13c-2724",
                Amount = "a",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddNonNumericMaxRetryIfFailed()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = "C5222-Ebcf7ec375bc242bfa1367678a6ecf13c-2724",
                Amount = "10",
                CurrencyIsoCode = "364",
                MaxRetryIfFailed = "a"
            };
        }

        private static RequestModel AddEmptyTransactionId()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = string.Empty,
                Amount = "10",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddInvalidTransactionId()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = "1234",
                Amount = "10",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddEmptyCurrencyIsoCode()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = "C5222-Ebcf7ec375bc242bfa1367678a6ecf13c-2724",
                Amount = "10",
                CurrencyIsoCode = ""
            };
        }

        private static RequestModel AddInvalidTransferDate()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                TransactionId = "C5222-Ebcf7ec375bc242bfa1367678a6ecf13c-2724",
                Amount = "10",
                CurrencyIsoCode = "364",
                TransferDate= "1401/20/40 06:04:06.481"
            };
        }
    }
}
