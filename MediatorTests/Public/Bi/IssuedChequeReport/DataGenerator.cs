using Mediator.In.Bi.IssuedChequeReport.Models;
using Xunit;

namespace MediatorTests.Public.Bi.IssuedChequeReport
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyCommitedDepositNumber(),
                   AddNonNumericChequeAmountFrom(),
                   AddNonNumericChequeAmountTo(),
                   AddNonNumericChequeSerialFrom(),
                   AddNonNumericChequeSerialTo(),
                   AddNonNumericChequeStateId(),
                   AddNotDateFormatChequeDateFrom(),
                   AddNotDateFormatChequeDateTo(),
                   AddNotDateFormatChequeDepositDateFrom(),
                   AddNotDateFormatChequeDepositDateTo(),
                };
                return data;
            }
        }
        private static RequestModel AddEmptyCommitedDepositNumber()
        {
            return new RequestModel
            {
                CommitedDepositNumber = ""
            };
        }
        private static RequestModel AddNonNumericChequeAmountFrom()
        {
            return new RequestModel
            {
                CommitedDepositNumber = "203.60.100.1",
                ChequeAmountFrom = "a",
            };
        }
        private static RequestModel AddNonNumericChequeAmountTo()
        {
            return new RequestModel
            {
                CommitedDepositNumber = "203.60.100.1",
                ChequeAmountTo = "a",
            };
        }
        private static RequestModel AddNonNumericChequeSerialFrom()
        {
            return new RequestModel
            {
                CommitedDepositNumber = "203.60.100.1",
                ChequeSerialFrom = "a",
            };
        }
        private static RequestModel AddNonNumericChequeSerialTo()
        {
            return new RequestModel
            {
                CommitedDepositNumber = "203.60.100.1",
                ChequeSerialTo = "a",
            };
        }
        private static RequestModel AddNonNumericChequeStateId()
        {
            return new RequestModel
            {
                CommitedDepositNumber = "203.60.100.1",
                ChequeStateId = "a",
            };
        }
        private static RequestModel AddNotDateFormatChequeDateFrom()
        {
            return new RequestModel
            {
                CommitedDepositNumber = "203.60.100.1",
                ChequeDateFrom = "123",
            };
        }
        private static RequestModel AddNotDateFormatChequeDateTo()
        {
            return new RequestModel
            {
                CommitedDepositNumber = "203.60.100.1",
                ChequeDateTo = "123",
            };
        }
        private static RequestModel AddNotDateFormatChequeDepositDateFrom()
        {
            return new RequestModel
            {
                CommitedDepositNumber = "203.60.100.1",
                ChequeDepositDateFrom = "123",
            };
        }
        private static RequestModel AddNotDateFormatChequeDepositDateTo()
        {
            return new RequestModel
            {
                CommitedDepositNumber = "203.60.100.1",
                ChequeDepositDateTo = "123",
            };
        }
    }
}