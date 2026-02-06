namespace Mediator.In.Core.InquiaryFinalTrxStatus.End.Models.Responses
{
    public class PodBatchInquiryResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<PodResponseModel> ResultData { get; set; }
       
    }

    public class PodResponseModel
    {
        public string UserId { get; set; }
        public string SourceToolId { get; set; }
        public string Amount { get; set; }
        public string ToolCode { get; set; }
        public string DestinationToolId { get; set; }
        public string PaymentId { get; set; }
        public string SettlementId { get; set; }
        public string RefferenceNumber { get; set; }
        public string SettlementStatus { get; set; }
        public string DoneDate { get; set; }
        public string TransactionId { get; set; }
        public string IsSuccess { get; set; }
        public string Message { get; set; }
        public string RsCode { get; set; }
        public string SettlementType { get; set; }
        public string DetailType { get; set; }
    }
}
