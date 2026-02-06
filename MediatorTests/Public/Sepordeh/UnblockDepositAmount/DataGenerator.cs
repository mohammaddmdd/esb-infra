using Mediator.UnblockDepositAmount;
using Xunit;

namespace MediatorTests.Public.Sepordeh.UnblockDepositAmount
{
    internal class DataGenerator
    {
        public static TheoryData<Request> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<Request>()
                {
                   AddEmptyModel(),
                   AddEmptyDepositNumber(),
                   AddEmptyLetterReceiptDate(),
                   AddEmptyLetterTitle(),
                   AddEmptyLetterDate(),
                   AddEmptyLetterCause(),
                   AddEmptySwiftCode(),
                   AddEmptyPasswordIfHasPassword(),
                   AddInvalidLetterCause(),
                   AddInvalidCanceledBlockAmounts(),
                   AddInvalidLetterNumber()
                };
                return data;
            }
        }

        private static Request AddEmptyModel()
        {
            return new Request { };
        }

        private static Request AddEmptyDepositNumber()
        {
            return new Request
            {
                DepositNumber = "",
                LetterReceiptDate = "1400/04/23",
                LetterTitle = "abc",
                LetterDate = "1400/04/23",
                DeadlineDate = "1400/04/23",
                LetterCause = "stolenCause",
                SwiftCode = "IRR"
            };
        }

        private static Request AddEmptyLetterReceiptDate()
        {
            return new Request
            {
                DepositNumber = "390570000112010000002001",
                LetterReceiptDate = "",
                LetterTitle = "abc",
                LetterDate = "1400/04/23",
                DeadlineDate = "1400/04/23",
                LetterCause = "stolenCause",
                SwiftCode = "IRR"
            };
        }

        private static Request AddEmptyLetterTitle()
        {
            return new Request
            {
                DepositNumber = "390570000112010000002001",
                LetterReceiptDate = "1400/04/23",
                LetterTitle = "",
                LetterDate = "1400/04/23",
                DeadlineDate = "1400/04/23",
                LetterCause = "stolenCause",
                SwiftCode = "IRR"
            };
        }

        private static Request AddEmptyLetterDate()
        {
            return new Request
            {
                DepositNumber = "390570000112010000002001",
                LetterReceiptDate = "1400/04/23",
                LetterTitle = "abc",
                LetterDate = "",
                DeadlineDate = "1400/04/23",
                LetterCause = "stolenCause",
                SwiftCode = "IRR"
            };
        }
        private static Request AddEmptyLetterCause()
        {
            return new Request
            {
                DepositNumber = "390570000112010000002001",
                LetterReceiptDate = "1400/04/23",
                LetterTitle = "abc",
                LetterDate = "1400/04/23",
                DeadlineDate = "1400/04/23",
                LetterCause = "",
                SwiftCode = "IRR"
            };
        }

        private static Request AddEmptySwiftCode()
        {
            return new Request
            {
                DepositNumber = "390570000112010000002001",
                LetterReceiptDate = "1400/04/23",
                LetterTitle = "abc",
                LetterDate = "1400/04/23",
                DeadlineDate = "1400/04/23",
                LetterCause = "stolenCause",
                SwiftCode = ""
            };
        }

        private static Request AddEmptyPasswordIfHasPassword()
        {
            return new Request
            {
                DepositNumber = "390570000112010000002001",
                LetterReceiptDate = "1400/04/23",
                LetterTitle = "abc",
                LetterDate = "1400/04/23",
                DeadlineDate = "1400/04/23",
                LetterCause = "stolenCause",
                SwiftCode = "IRR",
                Haspassword = true,
                Password = ""
            };
        }

        private static Request AddInvalidLetterCause()
        {
            return new Request
            {
                DepositNumber = "390570000112010000002001",
                LetterReceiptDate = "1400/04/23",
                LetterTitle = "abc",
                LetterDate = "1400/04/23",
                DeadlineDate = "1400/04/23",
                LetterCause = "INVALID",
                SwiftCode = "IRR"
            };
        }

        private static Request AddInvalidCanceledBlockAmounts()
        {
            return new Request
            {
                DepositNumber = "390570000112010000002001",
                LetterReceiptDate = "1400/04/23",
                LetterTitle = "abc",
                LetterDate = "1400/04/23",
                DeadlineDate = "1400/04/23",
                LetterCause = "stolenCause",
                SwiftCode = "IRR",
                CanceledBlockAmounts = -1
            };
        }
        
       private static Request AddInvalidLetterNumber()
        {
            return new Request
            {
                DepositNumber = "390570000112010000002001",
                LetterReceiptDate = "1400/04/23",
                LetterTitle = "abc",
                LetterDate = "1400/04/23",
                DeadlineDate = "1400/04/23",
                LetterCause = "stolenCause",
                SwiftCode = "IRR",
                CanceledBlockAmounts = 10,
                LetterNumber = "123a456"
            };
        }
    }
}
