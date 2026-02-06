using Mediator.Dgt.Pod.Podium.SetOrder.Models.OutputRequstModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.Podium.SetOrder.Models
{
    public class OutputRequest
    {
        [JsonProperty("provider_code")]
        public string ProviderCode { get; set; }

        [JsonProperty("payment_type")]
        public int PaymentType { get; set; }

        [JsonProperty("receiver_comment")]
        public string ReceiverComment { get; set; }

        [JsonProperty("service_type")]
        public string ServiceType { get; set; }

        [JsonProperty("sender")]
        public OutputRequestSender Sender { get; set; }

        [JsonProperty("receiver")]
        public OutputRequestReceiver Receiver { get; set; }

        [JsonProperty("parcels")]
        public List<OutputRequestParcels> Parcels { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                ProviderCode = inputRequest.ProviderCode,
                PaymentType = inputRequest.PaymentType,
                ReceiverComment = inputRequest.ReceiverComment,
                ServiceType = inputRequest.ServiceType,
                Sender = OutputRequestSender.Create(inputRequest.Sender),
                Receiver = OutputRequestReceiver.Create(inputRequest.Receiver),
                Parcels = inputRequest.Parcels?.Select(OutputRequestParcels.Create).ToList()
            };
        }
    }
}
