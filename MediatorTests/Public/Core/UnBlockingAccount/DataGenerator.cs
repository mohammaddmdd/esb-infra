using Mediator.In.Core.UnBlockingAccount.Models;
using Xunit;

namespace MediatorTests.Public.Core.UnBlockingAccount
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
                   AddEmptyTransactionDate(),
                   AddNotDateFormatTransactionDate(),
                   AddEmptyTransactionTime(),
                   AddEmptyDepositNumberOrIban(),
                   AddEmptyOperatorCode(),
                   AddEmptyTerminalNumber(),
                   AddEmptyReasonBlockingAccount(),
                   AddEmptyLetterDate(),
                   AddNotDateFormatLetterDate(),
                   AddEmptyLetterNumber(),
                   AddEmptyApplicant(),
                   AddEmptyAmount(),
                   AddNonNumericAmount(),
                   AddEmptyTraceNumber()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyTransactionDate()
        {
            return new RequestModel
            {
                TransactionDate = "",
                TransactionTime ="00:00:00.0",
                DepositNumberOrIban ="IR140570032304000010007001",
                OperatorCode ="1111",
                TerminalNumber ="1111",
                ReasonBlockingAccount ="otherBlockCause",
                LetterDate ="1398/09/30",
                LetterNumber ="11111",
                Applicant ="ali",
                Amount  = "1",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddNotDateFormatTransactionDate()
        {
            return new RequestModel
            {
                TransactionDate = "139855/40",
                TransactionTime = "00:00:00.0",
                DepositNumberOrIban = "IR140570032304000010007001",
                OperatorCode = "1111",
                TerminalNumber = "1111",
                ReasonBlockingAccount = "otherBlockCause",
                LetterDate = "1398/09/30",
                LetterNumber = "11111",
                Applicant = "ali",
                Amount = "1",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddEmptyTransactionTime()
        {
            return new RequestModel
            {
                TransactionDate = "1398/09/30",
                TransactionTime = "",
                DepositNumberOrIban = "IR140570032304000010007001",
                OperatorCode = "1111",
                TerminalNumber = "1111",
                ReasonBlockingAccount = "otherBlockCause",
                LetterDate = "1398/09/30",
                LetterNumber = "11111",
                Applicant = "ali",
                Amount = "1",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddEmptyDepositNumberOrIban()
        {
            return new RequestModel
            {
                TransactionDate = "1398/09/30",
                TransactionTime = "00:00:00.0",
                DepositNumberOrIban = "",
                OperatorCode = "1111",
                TerminalNumber = "1111",
                ReasonBlockingAccount = "otherBlockCause",
                LetterDate = "1398/09/30",
                LetterNumber = "11111",
                Applicant = "ali",
                Amount = "1",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddEmptyOperatorCode()
        {
            return new RequestModel
            {
                TransactionDate = "1398/09/30",
                TransactionTime = "00:00:00.0",
                DepositNumberOrIban = "IR140570032304000010007001",
                OperatorCode = "",
                TerminalNumber = "1111",
                ReasonBlockingAccount = "otherBlockCause",
                LetterDate = "1398/09/30",
                LetterNumber = "11111",
                Applicant = "ali",
                Amount = "1",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddEmptyTerminalNumber()
        {
            return new RequestModel
            {
                TransactionDate = "1398/09/30",
                TransactionTime = "00:00:00.0",
                DepositNumberOrIban = "IR140570032304000010007001",
                OperatorCode = "1111",
                TerminalNumber = "",
                ReasonBlockingAccount = "otherBlockCause",
                LetterDate = "1398/09/30",
                LetterNumber = "11111",
                Applicant = "ali",
                Amount = "1",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddEmptyReasonBlockingAccount()
        {
            return new RequestModel
            {
                TransactionDate = "1398/09/30",
                TransactionTime = "00:00:00.0",
                DepositNumberOrIban = "IR140570032304000010007001",
                OperatorCode = "1111",
                TerminalNumber = "1111",
                ReasonBlockingAccount = "",
                LetterDate = "1398/09/30",
                LetterNumber = "11111",
                Applicant = "ali",
                Amount = "1",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddEmptyLetterDate()
        {
            return new RequestModel
            {
                TransactionDate = "1398/09/30",
                TransactionTime = "00:00:00.0",
                DepositNumberOrIban = "IR140570032304000010007001",
                OperatorCode = "1111",
                TerminalNumber = "1111",
                ReasonBlockingAccount = "otherBlockCause",
                LetterDate = "",
                LetterNumber = "11111",
                Applicant = "ali",
                Amount = "1",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddNotDateFormatLetterDate()
        {
            return new RequestModel
            {
                TransactionDate = "1398/10/20",
                TransactionTime = "00:00:00.0",
                DepositNumberOrIban = "IR140570032304000010007001",
                OperatorCode = "1111",
                TerminalNumber = "1111",
                ReasonBlockingAccount = "otherBlockCause",
                LetterDate = "1390930",
                LetterNumber = "11111",
                Applicant = "ali",
                Amount = "1",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddEmptyLetterNumber()
        {
            return new RequestModel
            {
                TransactionDate = "1398/10/20",
                TransactionTime = "00:00:00.0",
                DepositNumberOrIban = "IR140570032304000010007001",
                OperatorCode = "1111",
                TerminalNumber = "1111",
                ReasonBlockingAccount = "otherBlockCause",
                LetterDate = "1398/09/30",
                LetterNumber = "",
                Applicant = "ali",
                Amount = "1",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddEmptyApplicant()
        {
            return new RequestModel
            {
                TransactionDate = "1398/10/20",
                TransactionTime = "00:00:00.0",
                DepositNumberOrIban = "IR140570032304000010007001",
                OperatorCode = "1111",
                TerminalNumber = "1111",
                ReasonBlockingAccount = "otherBlockCause",
                LetterDate = "1398/09/30",
                LetterNumber = "11111",
                Applicant = "",
                Amount = "1",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddEmptyAmount()
        {
            return new RequestModel
            {
                TransactionDate = "1398/10/20",
                TransactionTime = "00:00:00.0",
                DepositNumberOrIban = "IR140570032304000010007001",
                OperatorCode = "1111",
                TerminalNumber = "1111",
                ReasonBlockingAccount = "otherBlockCause",
                LetterDate = "1398/09/30",
                LetterNumber = "11111",
                Applicant = "ali",
                Amount = "",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddNonNumericAmount()
        {
            return new RequestModel
            {
                TransactionDate = "1398/10/20",
                TransactionTime = "00:00:00.0",
                DepositNumberOrIban = "IR140570032304000010007001",
                OperatorCode = "1111",
                TerminalNumber = "1111",
                ReasonBlockingAccount = "otherBlockCause",
                LetterDate = "1398/09/30",
                LetterNumber = "11111",
                Applicant = "ali",
                Amount = "a",
                TraceNumber = "19001008222"
            };
        }

        private static RequestModel AddEmptyTraceNumber()
        {
            return new RequestModel
            {
                TransactionDate = "1398/10/20",
                TransactionTime = "00:00:00.0",
                DepositNumberOrIban = "IR140570032304000010007001",
                OperatorCode = "1111",
                TerminalNumber = "1111",
                ReasonBlockingAccount = "otherBlockCause",
                LetterDate = "1398/09/30",
                LetterNumber = "11111",
                Applicant = "ali",
                Amount = "1",
                TraceNumber = ""
            };
        }
    }
}
