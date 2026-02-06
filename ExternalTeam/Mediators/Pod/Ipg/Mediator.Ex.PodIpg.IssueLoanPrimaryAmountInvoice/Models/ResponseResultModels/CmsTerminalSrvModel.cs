using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResponseResultModels
{
    public class ResponseCmsTerminalSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("terminalNumber")]
        public long? TerminalNumber { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }
    }
}
