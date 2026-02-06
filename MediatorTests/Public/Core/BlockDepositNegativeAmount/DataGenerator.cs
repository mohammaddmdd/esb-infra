using Mediator.In.Core.BlockDepositNegativeAmount.Model;
using ServiceBus.ApiGateway.BTM.Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Core.BlockDepositNegativeAmount
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowDataWithRequestModel
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddEmptyTransactionId(),
                   AddEmptyDepositNumber(),
                   AddEmptyLetterTitle(),
                   AddEmptySwiftCode(),
                   AddEmptyLetterNumber(),
                   AddEmptyBlockTypes(),
                   AddEmptyLetterReceiptDate(),
                   AddEmptyLetterDate(),
                   AddEmptyLetterCause(),
                   AddInCorrectDateFormatLetterReceiptDate(),
                   AddInCorrectDateFormatLetterDate()
                };
                return data;
            }
        }
        public static TheoryData<string> ExceptionInFlowDataWithoutRequestModel
        {
            get
            {
                var data = new TheoryData<string>()
                {
                    AddModelWithoutBlockAmounts(),
                    AddModelWithoutMortgageService(),
                };
                return data;
            }
        }

        private static RequestModel AddEmptyTransactionId()
        {
            return new RequestModel
            {
                TransactionId = "",
                DepositNumber = "1.2255.106114.1",
                LetterTitle = "JudiciaryAccountBlock",
                SwiftCode = "IRR",
                LetterNumber = "844542584",
                BlockTypes = "partialAmountBlockType",
                BlockAmounts = 10000,
                LetterDate = "1400/02/01",
                LetterReceiptDate = "1400/02/01",
                LetterCause = "otherBlockCause",
                MortgageService = true,

            };
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }
        private static RequestModel AddEmptyDepositNumber()
        {
            return new RequestModel
            {
                TransactionId = "C5163-E294e975a235a4864894a02850683dd15-20211018135421550-3167",
                DepositNumber = "",
                LetterTitle = "JudiciaryAccountBlock",
                SwiftCode = "IRR",
                LetterNumber = "844542584",
                BlockTypes = "partialAmountBlockType",
                BlockAmounts = 10000,
                LetterDate = "1400/02/01",
                LetterReceiptDate = "1400/02/01",
                LetterCause = "otherBlockCause",
                MortgageService = true,

            };
        }
        private static RequestModel AddEmptyLetterTitle()
        {
            return new RequestModel
            {
                TransactionId = "C5163-E294e975a235a4864894a02850683dd15-20211018135421550-3167",
                DepositNumber = "1.2255.106114.1",
                LetterTitle = "",
                SwiftCode = "IRR",
                LetterNumber = "844542584",
                BlockTypes = "partialAmountBlockType",
                BlockAmounts = 10000,
                LetterDate = "1400/02/01",
                LetterReceiptDate = "1400/02/01",
                LetterCause = "otherBlockCause",
                MortgageService = true,

            };
        }
        private static RequestModel AddEmptySwiftCode()
        {
            return new RequestModel
            {
                TransactionId = "C5163-E294e975a235a4864894a02850683dd15-20211018135421550-3167",
                DepositNumber = "1.2255.106114.1",
                LetterTitle = "JudiciaryAccountBlock",
                SwiftCode = "",
                LetterNumber = "844542584",
                BlockTypes = "partialAmountBlockType",
                BlockAmounts = 10000,
                LetterDate = "1400/02/01",
                LetterReceiptDate = "1400/02/01",
                LetterCause = "otherBlockCause",
                MortgageService = true,

            };
        }
        private static RequestModel AddEmptyLetterNumber()
        {
            return new RequestModel
            {
                TransactionId = "C5163-E294e975a235a4864894a02850683dd15-20211018135421550-3167",
                DepositNumber = "1.2255.106114.1",
                LetterTitle = "JudiciaryAccountBlock",
                SwiftCode = "IRR",
                LetterNumber = "",
                BlockTypes = "partialAmountBlockType",
                BlockAmounts = 10000,
                LetterDate = "1400/02/01",
                LetterReceiptDate = "1400/02/01",
                LetterCause = "otherBlockCause",
                MortgageService = true,

            };
        }
        private static RequestModel AddEmptyBlockTypes()
        {
            return new RequestModel
            {
                TransactionId = "C5163-E294e975a235a4864894a02850683dd15-20211018135421550-3167",
                DepositNumber = "1.2255.106114.1",
                LetterTitle = "JudiciaryAccountBlock",
                SwiftCode = "IRR",
                LetterNumber = "844542584",
                BlockTypes = "",
                BlockAmounts = 10000,
                LetterDate = "1400/02/01",
                LetterReceiptDate = "1400/02/01",
                LetterCause = "otherBlockCause",
                MortgageService = true,

            };
        }
        private static RequestModel AddEmptyLetterDate()
        {
            return new RequestModel
            {
                TransactionId = "C5163-E294e975a235a4864894a02850683dd15-20211018135421550-3167",
                DepositNumber = "1.2255.106114.1",
                LetterTitle = "JudiciaryAccountBlock",
                SwiftCode = "IRR",
                LetterNumber = "844542584",
                BlockTypes = "partialAmountBlockType",
                BlockAmounts = 10000,
                LetterDate = "",
                LetterReceiptDate = "1400/02/01",
                LetterCause = "otherBlockCause",
                MortgageService = true,

            };
        }
        private static RequestModel AddEmptyLetterReceiptDate()
        {
            return new RequestModel
            {
                TransactionId = "C5163-E294e975a235a4864894a02850683dd15-20211018135421550-3167",
                DepositNumber = "1.2255.106114.1",
                LetterTitle = "JudiciaryAccountBlock",
                SwiftCode = "IRR",
                LetterNumber = "844542584",
                BlockTypes = "partialAmountBlockType",
                BlockAmounts = 10000,
                LetterDate = "1400/02/01",
                LetterReceiptDate = "",
                LetterCause = "otherBlockCause",
                MortgageService = true,

            };
        }
        private static RequestModel AddEmptyLetterCause()
        {
            return new RequestModel
            {
                TransactionId = "C5163-E294e975a235a4864894a02850683dd15-20211018135421550-3167",
                DepositNumber = "1.2255.106114.1",
                LetterTitle = "JudiciaryAccountBlock",
                SwiftCode = "IRR",
                LetterNumber = "844542584",
                BlockTypes = "partialAmountBlockType",
                BlockAmounts = 10000,
                LetterDate = "1400/02/01",
                LetterReceiptDate = "1400/02/01",
                LetterCause = "",
                MortgageService = true,

            };
        }
        private static RequestModel AddInCorrectDateFormatLetterReceiptDate()
        {
            return new RequestModel
            {
                TransactionId = "C5163-E294e975a235a4864894a02850683dd15-20211018135421550-3167",
                DepositNumber = "1.2255.106114.1",
                LetterTitle = "JudiciaryAccountBlock",
                SwiftCode = "IRR",
                LetterNumber = "844542584",
                BlockTypes = "partialAmountBlockType",
                BlockAmounts = 10000,
                LetterDate = "1400/02/01",
                LetterReceiptDate = "14001",
                LetterCause = "otherBlockCause",
                MortgageService = true
            };
        }
        private static RequestModel AddInCorrectDateFormatLetterDate()
        {
            return new RequestModel
            {
                TransactionId = "C5163-E294e975a235a4864894a02850683dd15-20211018135421550-3167",
                DepositNumber = "1.2255.106114.1",
                LetterTitle = "JudiciaryAccountBlock",
                SwiftCode = "IRR",
                LetterNumber = "844542584",
                BlockTypes = "partialAmountBlockType",
                BlockAmounts = 10000,
                LetterDate = "140000",
                LetterReceiptDate = "1400/02/01",
                LetterCause = "otherBlockCause",
                MortgageService = true
            };
        }
        private static string AddModelWithoutBlockAmounts()
        {
            return new
            {
                TransactionId = "C5163-E294e975a235a4864894a02850683dd15-20211018135421550-3167",
                DepositNumber = "1.2255.106114.1",
                LetterTitle = "JudiciaryAccountBlock",
                SwiftCode = "IRR",
                LetterNumber = "844542584",
                BlockTypes = "partialAmountBlockType",
                LetterDate = "1400/02/01",
                LetterReceiptDate = "1400/02/01",
                LetterCause = "otherBlockCause",
                MortgageService = true
            }.ToJson();
        }
        private static string AddModelWithoutMortgageService()
        {
            return new
            {
                TransactionId = "C5163-E294e975a235a4864894a02850683dd15-20211018135421550-3167",
                DepositNumber = "1.2255.106114.1",
                LetterTitle = "JudiciaryAccountBlock",
                SwiftCode = "IRR",
                LetterNumber = "844542584",
                BlockTypes = "partialAmountBlockType",
                BlockAmounts = 10000,
                LetterDate = "1400/02/01",
                LetterReceiptDate = "1400/02/01",
                LetterCause = "otherBlockCause"
            }.ToJson();
        }
    }
}
