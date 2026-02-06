namespace Mediator.Ex.Pod.TransferList.Interfaces
{
    public interface IInputRequest
    {
        string SrcUserId { get; set; }
        string Wallet { get; set; }
        string ToolCode { get; set; }
        string ToolId { get; set; }
        string Type { get; set; }
        string FromAmount { get; set; }
        string ToAmount { get; set; }
        string TransactionId { get; set; }
        string FromDate { get; set; }
        string ToDate { get; set; }
        int Offset { get; set; }
        int Size { get; set; }
    }
}
