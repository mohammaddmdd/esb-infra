using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.DeadCustomerDepositInfo.End.Models
{
    public class ResultDataModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public string DeathDate { get; set; }
        public string NationalCode { get; set; }
        public List<Deposit> Deposits { get; set; }
        public List<BonCardTransactionInfo> BonCardTransactionInfo { get; set; }

        public static ResultDataModel Create(DeadCustomerDepositInfoResponseModel deadCustomerDepositInfoResponseModel, BatchInquiryCardTransactionResponseModel batchInquiryCardTransactionResponseModel)
        {
            var deposits = deadCustomerDepositInfoResponseModel?.DeadCustomerDepositInfoList?.DeadCustomerDepositsVO?.Select(deposit => new Deposit
            {
                DepositNumber = deposit?.DepositNumber,
                Iban = deposit?.Iban,
                DepositType = deposit?.DepositType,
                CurrentAmount = deposit?.CurrentAmount,
                CurrentWithdrawableAmount = deposit?.CurrentWithdrawableAmount,
                DepositTransactionInfo = deposit?.DeadCustomerDepositTransactionsInfoVOS?.DeadCustomerDepositTransactionsInfoVO?.Select(depositTransactionInfo => new DepositTransactionInfo
                {
                    RemainingTransaction = depositTransactionInfo?.RemainingTransaction,
                    TransactionAmount = depositTransactionInfo?.TransactionAmount,
                    TransactionDate = depositTransactionInfo?.TransactionDate,
                    TransactionTime = depositTransactionInfo?.TransactionTime,
                    TransactionAmountType = depositTransactionInfo?.TransactionAmontType,
                    SideNationalCode = depositTransactionInfo?.SideNationalCode,
                    InitDocumentNumber = depositTransactionInfo?.OtherValues?.GetValue("initDocumentNumber"),
                    GateType = depositTransactionInfo?.OtherValues?.GetValue("gateType"),
                    GateSequence = depositTransactionInfo?.OtherValues?.GetValue("gateSequence"),
                    TerminalNumber = depositTransactionInfo?.OtherValues?.GetValue("terminalNumber"),
                    SideImd = depositTransactionInfo?.OtherValues?.GetValue("sideImd"),
                    SideName = depositTransactionInfo?.OtherValues?.GetValue("sideName"),
                    AcquirerImd = depositTransactionInfo?.OtherValues?.GetValue("acquirerImd"),
                    AcquireCode = depositTransactionInfo?.OtherValues?.GetValue("acquireCode"),
                    AcquireName = depositTransactionInfo?.OtherValues?.GetValue("acquireName"),
                    BankName = depositTransactionInfo?.OtherValues?.GetValue("bankName"),
                    PersuitNumber = depositTransactionInfo?.OtherValues?.GetValue("persuitNumber"),
                    TransactionSideDestDepositNum = depositTransactionInfo?.OtherValues?.GetValue("transactionSideDestDepositNum"),
                    Rrn = depositTransactionInfo?.OtherValues?.GetValue("rrn"),
                    TransactionSideSrcDepositNum = depositTransactionInfo?.OtherValues?.GetValue("transactionSideSrcDepositNum"),
                }).ToList()
            }).ToList();

            var bonCardTransactionInfo = batchInquiryCardTransactionResponseModel?.ResultData?.Select(item => new BonCardTransactionInfo
            {
                TransactionDate = item.TransactionDate,
                TransactionTime = item.TransactionTime,
                CardNumber = item.CardNumber,
                TransactionTypeName = item.TransactionTypeName,
                Amount = item.Amount,
                BankAcquireName = item.BankAcquireName,
                TerminalId = item.TerminalId,
                SecondCardNumber = item.SecondCardNumber,
                TransactionSequenceCounter = item.TransactionSequenceCounter,
                RefrenceId = item.RefrenceId,
                ResultName = item.ResultName
            }).ToList();

            return new ResultDataModel
            {
                FirstName = deadCustomerDepositInfoResponseModel?.FirstName,
                LastName = deadCustomerDepositInfoResponseModel?.LastName,
                FatherName = deadCustomerDepositInfoResponseModel?.FatherName,
                DeathDate = deadCustomerDepositInfoResponseModel?.DeathDate,
                NationalCode = deadCustomerDepositInfoResponseModel?.NationalCode,
                Deposits = deposits,
                BonCardTransactionInfo = bonCardTransactionInfo,
            };
        }
    }

    public class Deposit
    {
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string DepositType { get; set; }
        public string CurrentAmount { get; set; }
        public string CurrentWithdrawableAmount { get; set; }
        public List<DepositTransactionInfo> DepositTransactionInfo { get; set; }
    }

    public class BonCardTransactionInfo
    {
        public string TransactionDate { get; set; }
        public string TransactionTime { get; set; }
        public string CardNumber { get; set; }
        public string TransactionTypeName { get; set; }
        public string Amount { get; set; }
        public string BankAcquireName { get; set; }
        public string TerminalId { get; set; }
        public string SecondCardNumber { get; set; }
        public string TransactionSequenceCounter { get; set; }
        public string RefrenceId { get; set; }
        public string ResultName { get; set; }
    }

    public class DepositTransactionInfo
    {
        public string RemainingTransaction { get; set; }
        public string TransactionAmount { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionTime { get; set; }
        public string TransactionAmountType { get; set; }
        public string SideNationalCode { get; set; }
        public string InitDocumentNumber { get; set; }
        public string GateType { get; set; }
        public string GateSequence { get; set; }
        public string TerminalNumber { get; set; }
        public string SideImd { get; set; }
        public string SideName { get; set; }
        public string AcquirerImd { get; set; }
        public string AcquireCode { get; set; }
        public string AcquireName { get; set; }
        public string BankName { get; set; }
        public string PersuitNumber { get; set; }
        public string TransactionSideDestDepositNum { get; set; }
        public string Rrn { get; set; }
        public string TransactionSideSrcDepositNum { get; set; }
    }
}
