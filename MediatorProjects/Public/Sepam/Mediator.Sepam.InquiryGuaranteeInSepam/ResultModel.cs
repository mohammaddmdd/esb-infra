namespace Mediator.Sepam.InquiryGuaranteeInSepam
{
    class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultData ResultData { get; set; }
    }

    class ResultData
    {
        public string TrackingCode { get; set; }
        public string GuaranteeCode { get; set; }
        public string NationalId { get; set; }
        public string GuaranteeInfo { get; set; }
        public int Status { get; set; }
        public bool IsSusspend { get; set; }
        public PaymentStatus PaymentStatus { get; set; }

    }

    public enum PaymentStatus
    {
        Paid,
        NoPaid,
        Settlement
    }
}
