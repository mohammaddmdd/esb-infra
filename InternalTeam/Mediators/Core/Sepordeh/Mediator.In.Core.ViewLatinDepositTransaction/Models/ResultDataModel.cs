using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.ViewLatinDepositTransaction.Models
{
    public class ResultDataModel
    {
        public List<ResultInResultModel> Result { get; set; }
        public string BankName { get; set; }
        public string ReportDate { get; set; }
        public string ReportTime { get; set; }
        public string CurrencyName { get; set; }
        public string BranchCode { get; set; }
        public string ReportTitle { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string CustomerName { get; set; }
        public string Iban { get; set; }
        public string DepositStatus { get; set; }
        public string PeriodInitAmount { get; set; }
        public string PeriodEndAmount { get; set; }
        public string PeriodAvgAmount { get; set; }
        public string BlockAmount { get; set; }
        public string SumCreditor { get; set; }
        public string SumDebtor { get; set; }
        public string Teller { get; set; }

        public static ResultDataModel Create(LatinDepositTransactionInfoVO latinDepositTransaction)
        {
            return new ResultDataModel()
            {
                BankName = latinDepositTransaction?.BankName,
                BlockAmount = latinDepositTransaction?.BlockAmount,
                BranchCode = latinDepositTransaction?.BranchCode,
                CurrencyName = latinDepositTransaction?.CurrencyName,
                CustomerName = latinDepositTransaction?.CustomerName,
                DepositStatus = latinDepositTransaction?.DepositStatus,
                FromDate = latinDepositTransaction?.FromDate,
                Iban = latinDepositTransaction?.Iban,
                PeriodAvgAmount = latinDepositTransaction?.PeriodAvgAmount,
                PeriodEndAmount = latinDepositTransaction?.PeriodEndAmount,
                PeriodInitAmount = latinDepositTransaction?.PeriodInitAmount,
                ReportDate = latinDepositTransaction?.ReportDate,
                ReportTime = latinDepositTransaction?.ReportTime,
                ReportTitle = latinDepositTransaction?.ReportTitle,
                SumCreditor = latinDepositTransaction?.SumCreditor,
                SumDebtor = latinDepositTransaction?.SumDebtor,
                Teller = latinDepositTransaction?.Teller,
                ToDate = latinDepositTransaction?.ToDate,
                Result = latinDepositTransaction?.Logs?.LatinTransactionLogInfoVO?.Select(i => new ResultInResultModel()
                {
                    Balance = i?.Balance,
                    BranchCode = i?.BranchCode,
                    ChequeNumbers = i?.ChequeNumbers,
                    Date = i?.Date,
                    DebtorAmount = i?.DebtorAmount,
                    Description = i?.Description,
                    Time = i?.Time,
                    TransferMoneyBillNumber = i?.TransferMoneyBillNumber,
                    VoucherNumber = i?.VoucherNumber, 
                    TransactionAmount= i?.TransactionAmount,
                }).ToList()
            }; 
        }
    }

    public class ResultInResultModel
    {
        public string DebtorAmount { get; set; }
        public string BranchCode { get; set; }
        public string Balance { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string VoucherNumber { get; set; }
        public string Description { get; set; }
        public string ChequeNumbers { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string TransactionAmount { get; set; }
    }
}


