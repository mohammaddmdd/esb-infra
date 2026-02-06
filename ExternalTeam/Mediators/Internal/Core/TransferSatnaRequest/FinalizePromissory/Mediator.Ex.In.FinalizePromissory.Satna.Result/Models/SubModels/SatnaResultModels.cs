namespace Mediator.Ex.In.FinalizePromissory.Satna.Result.Models.SubModels
{
    public class SatnaResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string UserReferenceNumber { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
    }
}
