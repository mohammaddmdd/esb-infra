using Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Models.OutputRequestModel
{
    internal class OutputOtherEvent
    {
        [JsonProperty("otherProductName", NullValueHandling = NullValueHandling.Ignore)]
        public string OtherProductName { get; set; }

        [JsonProperty("otherProductDescription", NullValueHandling = NullValueHandling.Ignore)]
        public string OtherProductDescription { get; set; }

        public static OutputOtherEvent Create(InputOtherEvent data)
        {
            if (data == null)
                return null;

            return new OutputOtherEvent
            {
                OtherProductName = data.OtherProductName,
                OtherProductDescription = data.OtherProductDescription
            };
        }
    }
}
