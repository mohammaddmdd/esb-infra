using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.FullBlockingAccount.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionTime { get; set; }
        public string Iban { get; set; }
        public string OperatorCode { get; set; }
        public string TerminalNumber { get; set; }
        public string ReasonBlockingAccount { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string LetterDate { get; set; }
        public string LetterNumber { get; set; }
        public string Applicant { get; set; }
        public Port BlockPort { get; set; } = 0;
        public int? PersonType { get; set; }
        public int? Organization { get; set; }
        public string PersonCode { get; set; }
        public string DueDate { get; set; }
    }
    public enum Port
    {
        Pure,
        Siagh,
        Pod
    }
}
