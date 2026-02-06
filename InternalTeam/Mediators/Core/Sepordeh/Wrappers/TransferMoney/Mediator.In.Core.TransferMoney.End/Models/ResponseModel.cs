using System.Xml.Serialization;

namespace Mediator.In.Core.TransferMoney.End.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string Transactiondate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
    }
}