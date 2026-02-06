using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Core.SearchCheque.Models
{
    public class ResultDataModel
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
        public string SayadSerialNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OldOwnerIban { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsResolvedNegative { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsSingle { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsBlocked { get; set; }
        public static List<ResultDataModel> Set(List<ChequeSearchReturnVO> responseModel)
        {
            return new List<ResultDataModel>(responseModel.
                     Select(x => new ResultDataModel
                     {
                         Type = x?.Type,
                         ChequeNumber = x?.ChequeNumber,
                         ChequeAmount = x?.ChequeAmount,
                         SettlementAmount = x.SettlementAmount,
                         ChequeDate = x?.ChequeDate,
                         State = x?.State,
                         OwnerBankCode = x?.OwnerBankCode,
                         OwnerBankName = x?.OwnerBankName,
                         OwnerBranchName = x?.OwnerBranchName,
                         OwnerBranchCode = x?.OwnerBranchCode,
                         AcquireBankCode = x?.AcquireBankCode,
                         AcquireBankName = x?.AcquireBankName,
                         SettlementDate = x?.SettlementDate,
                         ChequeDepositDate = x?.ChequeDepositDate,
                         CommittedDepositNumber = x?.CommittedDepositNumber,
                         CommittedDepositTitle = x?.CommittedDepositTitle,
                         PayeeDepositNumber = x?.PayeeDepositNumber,
                         PayeeDepositTitle = x?.PayeeDepositTitle,
                         PrintedDate = x?.PrintedDate,
                         PrintedAmount = x?.PrintedAmount,
                         TransferMoneyBillNumber = x?.TransferMoneyBillNumber,
                         SayadSerialNumber = x?.SayadSerialNumber,
                         OldOwnerIban = x?.OldOwnerIban,
                         IsResolvedNegative = x?.IsResolvedNegative,
                         IsBlocked = x?.IsBlocked,
                         IsSingle = x?.IsSingle
                     }));
        }
    }
}
