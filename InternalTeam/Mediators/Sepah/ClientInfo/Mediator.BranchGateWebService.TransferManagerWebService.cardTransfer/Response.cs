namespace Mediator.BranchGateWebService.TransferManagerWebService.cardTransfer
{
    public class ResponseType
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string RefNumber { get; set; }
        public string SeqNumber { get; set; }
        public string TransDate { get; set; }
        public int RsCode { get; set; }
    }
}
