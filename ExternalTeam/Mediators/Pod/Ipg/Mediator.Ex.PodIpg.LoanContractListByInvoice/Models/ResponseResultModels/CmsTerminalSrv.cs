using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels
{
    public class CmsTerminalSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("terminalNumber")]
        public long? TerminalNumber { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}