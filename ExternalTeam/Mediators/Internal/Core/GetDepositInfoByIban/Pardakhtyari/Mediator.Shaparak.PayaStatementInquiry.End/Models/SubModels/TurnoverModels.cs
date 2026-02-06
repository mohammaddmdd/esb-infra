namespace Mediator.Shaparak.PayaStatementInquiry.End.Models.SubModels
{
    public class Turnover
    {
        public long voucherDate { get; set; }

        public string articleDescription { get; set; }

        public string voucherDescription { get; set; }

        public long amount { get; set; }

        public int turnoverType { get; set; }

        public long balance { get; set; }

        public string voucherBranchCode { get; set; }

        public string voucherBranchName { get; set; }

        public string referenceNumber { get; set; }

        public string voucherId { get; set; }
    }
}
