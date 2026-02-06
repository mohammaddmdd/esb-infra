using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.GetEstelamRI.Models.SubModels
{
    public class GetEstelamRiXmlResponsItem
    {
        [JsonProperty("EstelamResult3T")]
        public EstelamResult3T EstelamResult3T { get; set; }

        [JsonProperty("serviceStatus")]
        public List<EstelamServiceStatus> ServiceStatus { get; set; }
    }

    public class GetEstelamRiXmlResponsItemResult
    {
        public EstelamResult3TResult EstelamResult3T { get; set; }

        public static GetEstelamRiXmlResponsItemResult Set(GetEstelamRiXmlResponsItem item)
        {
            if (item is null)
                return null;

            return new GetEstelamRiXmlResponsItemResult
            {
                EstelamResult3T = EstelamResult3TResult.Set(item.EstelamResult3T)
            };
        }
    }
}
