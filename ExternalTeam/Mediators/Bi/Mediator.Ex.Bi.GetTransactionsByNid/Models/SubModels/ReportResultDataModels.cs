namespace Mediator.Ex.Bi.GetTransactionsByNid.Models.SubModels
{
    public class ReportResultData
    {
        public string Id { get; set; }

        public string SourceId { get; set; }

        public string CustomerType { get; set; }

        public string CustomerName { get; set; }

        public string CustomerFamily { get; set; }

        public string CustomerNationalNumber { get; set; }

        public string CommercialRegistrationNumber { get; set; }

        public string ForeignNationalId { get; set; }

        public string BankName { get; set; }

        public string BankCode { get; set; }

        public string AccountOpenBranchNumber { get; set; }

        public string AccountNumber { get; set; }

        public string AccountTypeStr { get; set; }

        public string TransactionDescription { get; set; }

        public string AccountOpenDate { get; set; }

        public string AccountStatus { get; set; }

        public string AccountTakeRight { get; set; }

        public string AccountPortion { get; set; }

        public string SupportAccountNumber { get; set; }

        public string AccountTurnOverDateFrom { get; set; }

        public string AccountTurnOverDateTo { get; set; }

        public string ReportIssueDate { get; set; }

        public string ReportIssueTime { get; set; }

        public string TransactionSequenceNumber { get; set; }

        public string TransactionDate { get; set; }

        public string TransactionTime { get; set; }

        public string TransactionBranchNumber { get; set; }

        public string TransactionUserId { get; set; }

        public string TransactionCode { get; set; }

        public string TransactionChannel { get; set; }

        public string TerminalCode { get; set; }

        public string DocumentNumber { get; set; }

        public string TransactionDebitAmount { get; set; }

        public string TransactionCreditorAmount { get; set; }

        public string SourceAccountNumber { get; set; }

        public string DestinationAccountNumber { get; set; }

        public string SourceIBAN { get; set; }

        public string DestinationIBAN { get; set; }

        public string SourceCardNumber { get; set; }

        public string DestinationCardNumber { get; set; }

        public string TransactionDestinationCustomerName { get; set; }

        public string TransactionDestinationFamily { get; set; }

        public string TransactionDestinationBankCode { get; set; }

        public string TransactionDestinationBankName { get; set; }

        public string TerminalId { get; set; }

        public string TerminalPspName { get; set; }

        public string ChequeSerialNumber { get; set; }

        public string AccountBalance { get; set; }

        public string SourceAccountBalance { get; set; }

        public string DestinationAccountBalance { get; set; }

        public string TransactionRequestNationalNumber { get; set; }

        public string AccountIBAN { get; set; }

        public string TransactionDescriptionCode { get; set; }

        public string AccountTypeCode { get; set; }

        public string AccountStatusCode { get; set; }

        public string TransactionChannelCode { get; set; }

        public string TerminalPspCode { get; set; }

        public string LetterNumber { get; set; }

        public string LetterDate { get; set; }

        public string ResponseLetterNumber { get; set; }

        public string ResponseLetterDate { get; set; }

        public string TotalRecordNumber { get; set; }

        public string AccountType { get; set; }

        public string CurrencyUnit { get; set; }

        public string CurrencyRate { get; set; }

        public string From { get; set; }

        public string To { get; set; }

        public static ReportResultData Set(ReportResponse responseData)
        {
            if (responseData is null)
                return null;

            return new ReportResultData
            {
                Id = responseData.Id,
                SourceId = responseData.SourceId,
                SourceAccountBalance = responseData.SourceAccountBalance,
                SourceAccountNumber = responseData.SourceAccountNumber,
                SourceCardNumber = responseData.SourceCardNumber,
                SourceIBAN = responseData.SourceIBAN,
                SupportAccountNumber = responseData.SupportAccountNumber,
                AccountStatus = responseData.AccountStatus,
                AccountBalance = responseData.AccountBalance,
                AccountIBAN = responseData.AccountIBAN,
                AccountNumber = responseData.AccountNumber,
                AccountOpenBranchNumber = responseData.AccountOpenBranchNumber,
                AccountOpenDate = responseData.AccountOpenDate,
                AccountPortion = responseData.AccountPortion,
                AccountStatusCode = responseData.AccountStatusCode,
                AccountTakeRight = responseData.AccountTakeRight,
                AccountTurnOverDateFrom = responseData.AccountTurnOverDateFrom,
                AccountTurnOverDateTo = responseData.AccountTurnOverDateTo,
                AccountType = responseData.AccountType,
                AccountTypeCode = responseData.AccountTypeCode,
                AccountTypeStr = responseData.AccountTypeStr,
                DestinationAccountBalance = responseData.DestinationAccountBalance,
                DestinationAccountNumber = responseData.DestinationAccountNumber,
                TransactionCreditorAmount = responseData.TransactionCreditorAmount,
                TransactionDebitAmount = responseData.TransactionDebitAmount,
                BankCode = responseData.BankCode,
                BankName = responseData.BankName,
                DestinationIBAN = responseData.DestinationIBAN,
                ChequeSerialNumber = responseData.ChequeSerialNumber,
                CommercialRegistrationNumber = responseData.CommercialRegistrationNumber,
                CurrencyRate = responseData.CurrencyRate,
                TransactionSequenceNumber = responseData.TransactionSequenceNumber,
                CurrencyUnit = responseData.CurrencyUnit,
                CustomerFamily = responseData.CustomerFamily,
                CustomerName = responseData.CustomerName,
                CustomerNationalNumber = responseData.CustomerNationalNumber,
                CustomerType = responseData.CustomerType,
                DestinationCardNumber = responseData.DestinationCardNumber,
                ForeignNationalId = responseData.ForeignNationalId,
                From = responseData.From,
                DocumentNumber = responseData.DocumentNumber,
                LetterDate = responseData.LetterNumber,
                ReportIssueDate = responseData.ReportIssueDate,
                LetterNumber = responseData.LetterNumber,
                ResponseLetterDate = responseData.ResponseLetterDate,
                ReportIssueTime = responseData.ReportIssueTime,
                ResponseLetterNumber = responseData.ResponseLetterNumber,
                TerminalCode = responseData.TerminalCode,
                TerminalId = responseData.TerminalId,
                TotalRecordNumber = responseData.TotalRecordNumber,
                TerminalPspCode = responseData.TerminalPspCode,
                TerminalPspName = responseData.TerminalPspName,
                To = responseData.To,
                TransactionBranchNumber = responseData.TransactionBranchNumber,
                TransactionChannel = responseData.TransactionChannel,
                TransactionChannelCode = responseData.TransactionChannelCode,
                TransactionCode = responseData.TransactionCode,
                TransactionDate = responseData.TransactionDate,
                TransactionDescription = responseData.TransactionDescription,
                TransactionDescriptionCode = responseData.TransactionDescriptionCode,
                TransactionDestinationBankCode = responseData.TransactionDestinationBankCode,
                TransactionDestinationBankName = responseData.TransactionDestinationBankName,
                TransactionDestinationCustomerName = responseData.TransactionDestinationCustomerName,
                TransactionDestinationFamily = responseData.TransactionDestinationFamily,
                TransactionRequestNationalNumber = responseData.TransactionRequestNationalNumber,
                TransactionTime = responseData.TransactionTime,
                TransactionUserId = responseData.TransactionUserId                
            };
        }
    }
}
