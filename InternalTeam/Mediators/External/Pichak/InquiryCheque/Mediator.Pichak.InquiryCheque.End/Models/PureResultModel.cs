using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
 

namespace Mediator.Pichak.InquiryCheque.End.Models
{
    public interface IPureResultModel
    {
        bool IsSuccess { get; set; }
        int RsCode { get; set; }
        string Message { get; set; }
    }
    
    public class PureResultModel : IPureResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public PureResultData ResultData { get; set; }

        public Result Set(PureResultData pureResultData)
        {
            if (pureResultData == null)
                return null;

            return new Result
            {
                SerialNo = pureResultData.SerialNo,
                SeriesNo = pureResultData.SeriesNo,
                FromIban = pureResultData.FromIban,
                Amount = pureResultData.Amount.ToSafeLong(),
                DueDate = pureResultData.DueDate,
                Description = pureResultData.Description,
                BankCode = pureResultData.BankCode,
                BranchCode = pureResultData.BranchCode,
                Currency = pureResultData.Currency,
                ChequeType = pureResultData.ChequeType,
                ChequeMedia = pureResultData.ChequeMedia,
                ChequeStatus = pureResultData.ChequeStatus,
                GuaranteeStatus = pureResultData.GuaranteeStatus,
                BlockStatus = pureResultData.BlockStatus,
                Locked = pureResultData.Locked,
                Holders = pureResultData.Holders,
                RequestTraceId = pureResultData.RequestTraceId,
                Reason = pureResultData.Reason,
                LockerBankCode = pureResultData.LockerBankCode,
                LockerBranchCode = pureResultData.LockerBranchCode,
                Signers = pureResultData.Signers,
                IssueDate = pureResultData.IssueDate,
                ToIban= pureResultData.ToIban,
            };
        }
    }
    public class PureResultData
    {
        public string RequestTraceId { get; set; }
        public string SayadId { get; set; }
        public string SerialNo { get; set; }
        public string SeriesNo { get; set; }
        public string FromIban { get; set; }
        public string Amount { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string Reason { get; set; }
        public string BankCode { get; set; }
        public string BranchCode { get; set; }
        public string Currency { get; set; }
        public string ChequeType { get; set; }
        public string ChequeMedia { get; set; }
        public string ChequeStatus { get; set; }
        public string GuaranteeStatus { get; set; }
        public string BlockStatus { get; set; }
        public string Locked { get; set; }
        public List<ChequeOwners> Holders { get; set; }
        public List<Signer> Signers { get; set; }
        public string LockerBankCode { get; set; }
        public string LockerBranchCode { get; set; }
        public string IssueDate { get; set; }
        public string ToIban { get; set; }

    }
   
}