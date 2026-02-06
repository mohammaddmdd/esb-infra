using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Cms.GetOrganizationBonCards.Models
{
    public interface IRequestBody  { }
    public class InputRequestModel: IRequestBody 
    {
        public string CustomerNumber { get; set; }
        public long? OrganizationId { get; set; }
        public string CardNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter),"PDateTime(yyyy/MM/dd)")]
        public string IssueDateFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter),"PDateTime(yyyy/MM/dd)")]
        public string IssueDateTo { get; set; }
        public int? CardState { get; set; }
        public int? FirstResult { get; set; }
        public int? MaxResult { get; set; }
        public int? OrganizationCode { get; set; }
    }
}
