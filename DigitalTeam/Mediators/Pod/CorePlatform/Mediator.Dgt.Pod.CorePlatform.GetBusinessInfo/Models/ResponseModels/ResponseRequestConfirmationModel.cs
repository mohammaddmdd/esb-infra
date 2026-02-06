using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels
{
    public class ResponseRequestConfirmation
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("requesterDescription")]
        public string RequesterDescription { get; set; }

        [JsonProperty("confirmerDescription")]
        public string ConfirmerDescription { get; set; }

        [JsonProperty("businessSoftSrv")]
        public ResponseBusinessSoft BusinessSoftServer { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("confirmer")]
        public ResponseOwner Confirmer { get; set; }

        [JsonProperty("requester")]
        public ResponseRequester Requester { get; set; }

        [JsonProperty("requestDate")]
        public long? RequestDate { get; set; }

        [JsonProperty("determineDate")]
        public long? DetermineDate { get; set; }

        [JsonProperty("businessDocumentSrvList")]
        public List<ResponseBusinessDocument> BusinessDocumentServers { get; set; }

    }
}
