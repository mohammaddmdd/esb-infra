using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models.SubModels
{
    public class BaseResultDataTest
    {
        public string RequestTraceId { get; set; }

        public static BaseResultDataTest Set(string traceId)
        {
            if (string.IsNullOrEmpty(traceId)) return null;

            return new BaseResultDataTest
            {
                RequestTraceId = traceId
            };
        }
    }
    public class ResultDataSuccessTest : BaseResultDataTest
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

        public List<HolderResultTest> Holders { get; set; }

        public List<SignerResultTest> Signers { get; set; }

        public string IssueDate { get; set; }

        public List<ChainResultTest> Chain { get; set; }

        public static ResultDataSuccessTest Set(ResponseTest response, string traceId)
        {
            if (response == null) return null;

            return new ResultDataSuccessTest
            {
                Amount = response.Amount,
                BankCode = response.BankCode,
                BlockStatus = response.BlockStatus,
                BranchCode = response.BranchCode,
                ChequeStatus = response.ChequeStatus,
                Currency = response.Currency,
                Description = response.Description,
                DueDate = response.DueDate,
                FromIban = response.FromIban,
                Locked = response.Locked,
                SerialNo = response.SerialNo,
                SeriesNo = response.SeriesNo,
                GuaranteeStatus = response.GuaranteeStatus,
                IssueDate = response.IssueDate,
                Reason = response.Reason,
                RequestTraceId = traceId,
                SayadId = response.SayadId,
                Chain = response.Chain.Select(ChainResultTest.Set).ToList(),
                Holders = response.Holders.Select(HolderResultTest.Set).ToList(),
                Signers = response.Signers.Select(SignerResultTest.Set).ToList()
            };
        }
    }
}
