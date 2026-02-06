namespace Mediator.In.CIF.TransferSepahAccount.End.Models
{
    public class BaseResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
    }
}
