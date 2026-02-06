using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Chakad.InquiryChequeInfo.Models.SubModels
{
    public class BaseResultData
    {
        public string RequestTraceId { get; set; }

        public static BaseResultData Set(string traceId)
        {
            if (string.IsNullOrEmpty(traceId)) return null;

            return new BaseResultData
            {
                RequestTraceId = traceId
            };
        }
    }
    public class ResultDataSuccess : BaseResultData
    {       
        public string SayadId { get; set; }

        public string SerialNo { get; set; }

        public string SeriesNo { get; set; }

        public string FromIban { get; set; }

        public long? Amount { get; set; }

        public string DueDate { get; set; }

        public string Description { get; set; }

        public int? Reason { get; set; }

        public string BankCode { get; set; }

        public string BranchCode { get; set; }

        public int? Currency { get; set; }

        public int? ChequeStatus { get; set; }

        public int? GuaranteeStatus { get; set; }

        public int? BlockStatus { get; set; }

        public int? Locked { get; set; }

        public List<HolderResult> Holders { get; set; }

        public List<SignerResult> Signers { get; set; }

        public string IssueDate { get; set; }

        public List<ChainResult> Chain { get; set; }

        public static ResultDataSuccess Set(Response response,string traceId)
        {
            if(response == null) return null;

            return new ResultDataSuccess
            {
                Amount = response.Amount,
                BankCode = response.BankCode,
                BlockStatus=response.BlockStatus,
                BranchCode=response.BranchCode,
                ChequeStatus=response.ChequeStatus,
                Currency=response.Currency,
                Description=response.Description,
                DueDate=response.DueDate,
                FromIban=response.FromIban,
                Locked=response.Locked,
                SerialNo=response.SerialNo,
                SeriesNo=response.SeriesNo,
                GuaranteeStatus=response.GuaranteeStatus,
                IssueDate=response.IssueDate,
                Reason=response.Reason,
                RequestTraceId= traceId,
                SayadId=response.SayadId,
                Chain=response.Chain.Select(ChainResult.Set).ToList(),
                Holders=response.Holders.Select(HolderResult.Set).ToList(),
                Signers=response.Signers.Select(SignerResult.Set).ToList()
            };
        }
    }
}
