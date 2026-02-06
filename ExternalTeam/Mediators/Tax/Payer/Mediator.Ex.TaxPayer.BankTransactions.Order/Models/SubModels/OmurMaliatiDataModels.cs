using System;

namespace Mediator.Ex.TaxPayer.BankTransactions.Order.Models.SubModels
{
    public class OmurMaliatiData
    {
        #region Properties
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

        public string TransactionDemandantNationalNumber { get; set; }

        public string CtrSerialNumber { get; set; }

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
#endregion

        #region Set
        public static OmurMaliatiData Set(ReportResponse report)
        {
            return new OmurMaliatiData
            {
                Id = report.Id,
                AccountIBAN = report.AccountIBAN,
                AccountBalance = report.AccountBalance,
                AccountNumber = report.AccountNumber,
                AccountOpenBranchNumber = report.AccountOpenBranchNumber,
                AccountOpenDate = report.AccountOpenDate,
                AccountPortion = report.AccountPortion,
                AccountStatus = report.AccountStatus,
                AccountStatusCode = report.AccountStatusCode,
                AccountTakeRight = report.AccountTakeRight,
                AccountTurnOverDateFrom = report.AccountTurnOverDateFrom,
                AccountTurnOverDateTo = report.AccountTurnOverDateTo,
                AccountType = report.AccountType,
                CurrencyUnit = report.CurrencyUnit,
                AccountTypeCode = report.AccountTypeCode,
                AccountTypeStr = report.AccountTypeStr,
                DestinationAccountBalance = report.DestinationAccountBalance,
                DestinationAccountNumber = report.DestinationAccountNumber,
                DestinationCardNumber = report.DestinationCardNumber,
                SourceAccountBalance = report.SourceAccountBalance,
                SourceAccountNumber = report.SourceAccountNumber,
                SourceCardNumber = report.SourceCardNumber,
                SourceIBAN = report.SourceIBAN,
                SourceId = report.SourceId,
                SupportAccountNumber = report.SupportAccountNumber,
                ChequeSerialNumber = report.ChequeSerialNumber,
                CtrSerialNumber = report.CtrSerialNumber,
                TransactionSequenceNumber = report.TransactionSequenceNumber,
                BankCode = report.BankCode,
                DestinationIBAN = report.DestinationIBAN,
                DocumentNumber = report.DocumentNumber,
                BankName = report.BankName,
                CommercialRegistrationNumber = report.CommercialRegistrationNumber,
                LetterDate = report.LetterDate,
                CurrencyRate = report.CurrencyRate,
                ReportIssueDate = report.ReportIssueDate,
                CustomerFamily = report.CustomerFamily,
                CustomerName = report.CustomerName,
                CustomerNationalNumber = report.CustomerNationalNumber,
                CustomerType = report.CustomerType,
                ForeignNationalId = report.ForeignNationalId,
                From = report.From,
                TransactionCreditorAmount = report.TransactionCreditorAmount,
                LetterNumber = report.LetterNumber,
                ReportIssueTime = report.ReportIssueTime,
                TransactionDebitAmount = report.TransactionDebitAmount,
                ResponseLetterDate = report.ResponseLetterDate,
                TransactionDate = report.TransactionDate,
                ResponseLetterNumber = report.ResponseLetterNumber,
                TerminalCode = report.TerminalCode,
                TerminalId = report.TerminalId,
                TerminalPspCode = report.TerminalPspCode,
                TransactionDescriptionCode = report.TransactionDescriptionCode,
                TerminalPspName = report.TerminalPspName,
                To = report.To,
                TotalRecordNumber = report.TotalRecordNumber,
                TransactionBranchNumber = report.TransactionBranchNumber,
                TransactionDescription = report.TransactionDescription,
                TransactionDestinationBankCode = report.TransactionDestinationBankCode,
                TransactionChannel = report.TransactionChannel,
                TransactionChannelCode = report.TransactionChannelCode,
                TransactionCode = report.TransactionCode,
                TransactionDestinationBankName = report.TransactionDestinationBankName,
                TransactionDestinationCustomerName = report.TransactionDestinationCustomerName,
                TransactionRequestNationalNumber = report.TransactionRequestNationalNumber,
                TransactionDestinationFamily = report.TransactionDestinationFamily,
                TransactionTime = report.TransactionTime,
                TransactionUserId = report.TransactionUserId,
                TransactionDemandantNationalNumber = report.TransactionDemandantNationalNumber,

            };
        }
        #endregion

        #region SetNotFound
        public static OmurMaliatiData SetNotFound(BodyData body)
        {
            return new OmurMaliatiData
            {
                Id = string.Empty,
                AccountIBAN = string.Empty,
                AccountBalance = string.Empty,
                AccountNumber = string.Empty,
                AccountOpenBranchNumber = string.Empty,
                AccountOpenDate = string.Empty,
                AccountPortion = string.Empty,
                AccountStatus = string.Empty,
                AccountStatusCode = string.Empty,
                AccountTakeRight = string.Empty,
                AccountTurnOverDateFrom = string.Empty,
                AccountTurnOverDateTo = string.Empty,
                AccountType = string.Empty,
                CurrencyUnit = string.Empty,
                AccountTypeCode = string.Empty,
                AccountTypeStr = string.Empty,
                DestinationAccountBalance = string.Empty,
                DestinationAccountNumber = string.Empty,
                DestinationCardNumber = string.Empty,
                SourceAccountBalance = string.Empty,
                SourceAccountNumber = string.Empty,
                SourceCardNumber = string.Empty,
                SourceIBAN = string.Empty,
                SupportAccountNumber = string.Empty,
                ChequeSerialNumber = string.Empty,
                CtrSerialNumber = string.Empty,
                TransactionSequenceNumber = string.Empty,
                BankCode = string.Empty,
                DestinationIBAN = string.Empty,
                DocumentNumber = string.Empty,
                BankName = string.Empty,
                LetterDate = string.Empty,
                CurrencyRate = string.Empty,
                ReportIssueDate = string.Empty,
                CustomerFamily = string.Empty,
                CustomerName = string.Empty,
                CustomerType = string.Empty,
                TransactionCreditorAmount = string.Empty,
                LetterNumber = string.Empty,
                ReportIssueTime = string.Empty,
                TransactionDebitAmount = string.Empty,
                ResponseLetterDate = string.Empty,
                TransactionDate = string.Empty,
                ResponseLetterNumber = string.Empty,
                TerminalCode = string.Empty,
                TerminalId = string.Empty,
                TerminalPspCode = string.Empty,
                TransactionDescriptionCode = string.Empty,
                TerminalPspName = string.Empty,
                TransactionBranchNumber = string.Empty,
                TransactionDescription = string.Empty,
                TransactionDestinationBankCode = string.Empty,
                TransactionChannel = string.Empty,
                TransactionChannelCode = string.Empty,
                TransactionCode = string.Empty,
                TransactionDestinationBankName = string.Empty,
                TransactionDestinationCustomerName = string.Empty,
                TransactionRequestNationalNumber = string.Empty,
                TransactionDestinationFamily = string.Empty,
                TransactionTime = string.Empty,
                TransactionUserId = string.Empty,
                TransactionDemandantNationalNumber = string.Empty,
                CommercialRegistrationNumber = body.PersonType.Equals("2", StringComparison.OrdinalIgnoreCase) ? body.NationalCode : string.Empty,
                CustomerNationalNumber = body.PersonType.Equals("1", StringComparison.OrdinalIgnoreCase) ? body.NationalCode : string.Empty,
                ForeignNationalId = !body.PersonType.Equals("2", StringComparison.OrdinalIgnoreCase) && !body.PersonType.Equals("1", StringComparison.OrdinalIgnoreCase) ? body.NationalCode : string.Empty,
                TotalRecordNumber = "0",
                SourceId = "0",
                From = body.FromDate,
                To = body.ToDate
            };
        }
        #endregion

    }
}
