using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.External.Pichak.IssueChequeWrapper.Models
{
    public class SearchChequeResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<SearchChequeItem> ResultData { get; set; }
    }

   public class SearchChequeItem
    {
        public string Type { get; set; }
        public string ChequeNumber { get; set; }
        public string ChequeAmount { get; set; }
        public string SettlementAmount { get; set; }
        public string ChequeDate { get; set; }
        public string State { get; set; }
        public string OwnerBankCode { get; set; }
        public string OwnerBankName { get; set; }
        public string OwnerBranchCode { get; set; }
        public string OwnerBranchName { get; set; }
        public string AcquireBankName { get; set; }
        public string AcquireBankCode { get; set; }
        public string SettlementDate { get; set; }
        public string ChequeDepositDate { get; set; }
        public string CommittedDepositNumber { get; set; }
        public string CommittedDepositTitle { get; set; }
        public string PayeeDepositNumber { get; set; }
        public string PayeeDepositTitle { get; set; }
        public string PrintedDate { get; set; }
        public string PrintedAmount { get; set; }
        public string TransferMoneyBillNumber { get; set; }
    }
}
