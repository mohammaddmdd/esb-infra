using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;


namespace Mediator.Pichak.BranchStatus
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(26:26)=>1114")]
        public string FromIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:20)=>1114")]
        public string BranchUserId1 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:20)=>1114")]
        public string BranchUserId2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:2)=>1194")]
        public int NewStatus { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:250)=>1114")]
        public string Description { get; set; }

        internal PichakRequest SetPichakRequest()
        {
            return new PichakRequest()
            {
                sayadId = SayadId,
                fromIban = FromIban,
                branchUserId1 = BranchUserId1,
                branchUserId2 = BranchUserId2,
                newStatus = NewStatus,
                description = Description
            };
        }
    }
}
