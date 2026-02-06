using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Pichak.CancelCheque.Start
{
    internal class RequestModel
    {
        [JsonConverter(typeof(ValidateLengthRange), 0, 16, true)]
        public string SayadId { get; set; }
        [JsonConverter(typeof(ValidateLengthRange), 0,250, false)]
        public string CancelDescription { get; set; }
        public string Canceller { get; set; }
        public string NationalIdCanceller { get; set; }
        public string CancellerAgent { get; set; }
        public string NationalIdCancellerAgent { get; set; }
        [JsonConverter(typeof(ValidateLengthRange), 0, 3, true)]
        public string BankCode { get; set; }
    }
}
