using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.ShowLastChequeState.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || !response.ChequeSearchReturnVO.Any())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = response.ChequeSearchReturnVO.Select(x=> new ResultData
                {
                    AcquireBankCode = x.AcquireBankCode,
                    AcquireBankName = x.AcquireBankName,
                    BounceReason = x.BounceReason,
                    ChequeAmount = x.ChequeAmount,
                    ChequeDate = x.ChequeDate,
                    ChequeDepositDate = x.ChequeDepositDate,
                    ChequeMediaType = x.ChequeMediaType,
                    ChequeNumber = x.ChequeNumber,
                    CommittedDepositNumber = x.CommittedDepositNumber,
                    CommittedDepositTitle = x.CommittedDepositTitle,
                    Currency = x.Currency,
                    FirstBounceDate = x.FirstBounceDate,
                    IsBlocked = x.IsBlocked.ToSafeBool(),
                    IsBouncedBefore = x.IsBouncedBefore.ToSafeBool(),
                    IsPichakCheque= x.IsPichakCheque.ToSafeBool(),
                    IsResolvedNegative = x.IsResolvedNegative.ToSafeBool(),
                    IsSingle = x.IsSingle.ToSafeBool(),
                    OwnerBankCode = x.OwnerBankCode,
                    OwnerBankName = x.OwnerBankName,
                    OwnerBranchCode = x.OwnerBranchCode,
                    OwnerBranchName = x.OwnerBranchName,
                    PayeeDepositNumber = x.PayeeDepositNumber,
                    PayeeDepositTitle = x.PayeeDepositTitle,
                    PrintedAmount = x.PrintedAmount,
                    PrintedDate = x.PrintedDate,
                    SayadSerialNumber = x.SayadSerialNumber,
                    Seri = x.Seri,
                    Serial = x.Serial,
                    SettlementAmount = x.SettlementAmount,
                    SettlementDate = x.SettlementDate,
                    State = x.State,
                    TransferMoneyBillNumber = x.TransferMoneyBillNumber,
                    Type = x.Type
                }).ToList()
            };
        }
    }

    public class ResultData
    {
        public string Type { get; set; }
        public string ChequeNumber { get; set; }
        public string Seri { get; set; }
        public string Serial { get; set; }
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
        public bool IsBlocked { get; set; }
        public bool IsResolvedNegative { get; set; }
        public string SayadSerialNumber { get; set; }
        public bool IsSingle { get; set; }
        public string FirstBounceDate { get; set; }
        public string ChequeMediaType { get; set; }
        public bool IsPichakCheque { get; set; }
        public string BounceReason { get; set; }
        public bool IsBouncedBefore { get; set; }
        public string Currency { get; set; }
        
    }
}
