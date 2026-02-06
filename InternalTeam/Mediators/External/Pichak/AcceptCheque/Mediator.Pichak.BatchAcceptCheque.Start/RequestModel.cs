using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Pichak.BatchAcceptCheque.Start
{
    class RequestModel
    {

        [JsonConverter(typeof(ValidateLengthRange), 0, 3, true)]
        public string BankCode { get; set; }
        [JsonConverter(typeof(ValidateLengthRange), 0, 16, true)]
        public string SayadId { get; set; }
        [JsonConverter(typeof(ValidateLengthRange), 0, 2, true)]
        public short Accept { get; set; }
        [JsonConverter(typeof(ValidateLengthRange),  0,250, false)]
        public string AcceptDescription { get; set; }
        public string Acceptor { get; set; }
        public string AcceptorAgent { get; set; }
        public string NationalIdAcceptor { get; set; }
        public string NationalIdAcceptorAgent { get; set; }

    }
}
