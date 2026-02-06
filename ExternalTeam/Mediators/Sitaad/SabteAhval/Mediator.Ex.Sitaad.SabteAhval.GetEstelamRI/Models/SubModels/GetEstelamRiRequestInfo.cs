using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.GetEstelamRI.Models.SubModels
{
    public class GetEstelamRiRequestInfo
    {
        [JsonProperty("entry")]
        public List<GetEstelamRiRequestEntry> EntryResponse { get; set; }
    }

    public class GetEstelamRiRequestInfoResult
    {
        public List<GetEstelamRiRequestEntryResult> Entry { get; set; }

        public static GetEstelamRiRequestInfoResult Set(GetEstelamRiRequestInfo requestInfo)
        {
            if (requestInfo is null)
                return null;

            return new GetEstelamRiRequestInfoResult
            {
                Entry = requestInfo.EntryResponse.AnyNotNull() ? requestInfo.EntryResponse.Select(GetEstelamRiRequestEntryResult.Set).ToList() : new List<GetEstelamRiRequestEntryResult>()

            };
        }
    }
}
