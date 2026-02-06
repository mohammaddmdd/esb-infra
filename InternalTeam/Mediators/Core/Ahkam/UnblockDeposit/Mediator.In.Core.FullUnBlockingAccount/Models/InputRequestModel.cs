using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.FullUnBlockingAccount.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string TransactionDate { get; set; }
        public string TransactionTime { get; set; }
        public string Iban { get; set; }
        public string OperatorCode { get; set; }
        public string TerminalNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string LetterDate { get; set; }
        public string LetterNumber { get; set; }
        public string BlockLetterNumber { get; set; }
        public string Applicant { get; set; }
        public string TraceNumber { get; set; }
        public string TransactionId { get; set; }
        public string ReasonBlockingAccount { get; set; }
        public Port UnblockPort { get; set; } = 0;
        public int? PersonType { get; set; }
        public int? Organization { get; set; }
        public string PersonCode { get; set; }
        
    }
    public enum Port
    {
        Pure,
        Siagh,
        Pod
    }
}
