using Newtonsoft.Json;

namespace Mediator.In.CI.IntlAccMoneyGroupXferReq.Start.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string GateIndex { get; set; }
        public string GateType { get; set; }
        public string SourceAccountNumber { get; set; }
        public string SourceAccountType { get; set; }
        public string TotalAmount { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionTime { get; set; }
        public List<DestinationTransferInfoList> DestinationTransferInfoList { get; set; }
    }

    public class DestinationTransferInfoList
    {
        public string DestinationAccountNumber { get; set; }
        public string DestinationAccountType { get; set; }
        public string GateSequence { get; set; }
        public string OptionalDescription { get; set; }
        public string SpecialNumber { get; set; }
        public string TransactionAmount { get; set; }
    }
}

