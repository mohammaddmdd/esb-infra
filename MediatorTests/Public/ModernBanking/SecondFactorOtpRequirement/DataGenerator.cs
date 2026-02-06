using Mediator.In.ModernBanking.SecondFactorOtpRequirement.Models;
using Xunit;

namespace MediatorTests.Public.ModernBanking.SecondFactorOtpRequirement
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
                   AddEmptyTransactionType(),
                   AddNonNumericTransactionType(),
                   AddEmptyCurrencyIsoCode(),
                   AddNonNumericCurrencyIsoCode()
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
                Amount = "1000",
                TransactionType = "1",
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
                SourceDepositNumber = "",
                DestDepositNumber = "317.9050.996379.1",
                Amount = "1000",
                TransactionType = "1",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddEmptyDestDepositNumber()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "",
                Amount = "1000",
                TransactionType = "1",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddEmptyAmount()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                Amount = "",
                TransactionType = "1",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddNonNumericAmount()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                Amount = "a",
                TransactionType = "1",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddEmptyTransactionType()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                Amount = "1000",
                TransactionType = "",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddNonNumericTransactionType()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                Amount = "1000",
                TransactionType = "a",
                CurrencyIsoCode = "364"
            };
        }

        private static RequestModel AddEmptyCurrencyIsoCode()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                Amount = "1000",
                TransactionType = "1",
                CurrencyIsoCode = ""
            };
        }

        private static RequestModel AddNonNumericCurrencyIsoCode()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                DestDepositNumber = "317.9050.996379.1",
                Amount = "1000",
                TransactionType = "1",
                CurrencyIsoCode = "a"
            };
        }
    }
}
