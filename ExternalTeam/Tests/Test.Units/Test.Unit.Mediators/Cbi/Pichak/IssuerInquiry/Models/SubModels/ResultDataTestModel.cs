using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Models.SubModels
{
    public class ResultDataTest
    {
        public string RequestTraceId { get; set; }
        public string SayadId { get; set; }
        public string SerialNo { get; set; }
        public string SeriesNo { get; set; }
        public string FromIban { get; set; }
        public string Reason { get; set; }
        public string Amount { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string BankCode { get; set; }
        public string BranchCode { get; set; }
        public string Currency { get; set; }
        public int ChequeType { get; set; }
        public int ChequeMedia { get; set; }
        public int ChequeStatus { get; set; }
        public int GuaranteeStatus { get; set; }
        public int BlockStatus { get; set; }
        public int Locked { get; set; }
        public string IssueDate { get; set; }
        public List<Receiver> Receivers { get; set; }

        public static ResultDataTest Set(string requestTraceId, ResponseTest pichakResponse)
        {
            if (pichakResponse == null)
                return null;

            return new ResultDataTest
            {
                RequestTraceId = requestTraceId,
                Amount = pichakResponse.Amount,
                BankCode = pichakResponse.BankCode,
                BlockStatus = pichakResponse.BlockStatus,
                BranchCode = pichakResponse.BranchCode,
                ChequeMedia = pichakResponse.ChequeMedia,
                ChequeStatus = pichakResponse.ChequeStatus,
                ChequeType = pichakResponse.ChequeType,
                Currency = pichakResponse.Currency,
                Description = pichakResponse.Description,
                DueDate = pichakResponse.DueDate,
                FromIban = pichakResponse.FromIban,
                GuaranteeStatus = pichakResponse.GuaranteeStatus,
                IssueDate = pichakResponse.IssueDate,
                Locked = pichakResponse.Locked,
                Reason = pichakResponse.Reason,
                Receivers = pichakResponse.Receivers,
                SayadId = pichakResponse.SayadId,
                SerialNo = pichakResponse.SerialNo,
                SeriesNo = pichakResponse.SeriesNo,
            };
        }

        public static ResultDataTest Set(string requestTraceId)
        {
            if (string.IsNullOrWhiteSpace(requestTraceId))
                return null;

            return new ResultDataTest
            {
                RequestTraceId = requestTraceId
            };
        }
    }
}
