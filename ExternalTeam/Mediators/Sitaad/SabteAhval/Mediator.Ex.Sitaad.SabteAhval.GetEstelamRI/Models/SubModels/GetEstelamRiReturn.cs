using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Linq;

namespace Mediator.Ex.Sitaad.GetEstelamRI.Models.SubModels
{
    public class GetEstelamRiReturn
    {
        [JsonProperty("request")]
        public GetEstelamRiRequestInfo Request { get; set; }

        [JsonProperty("response_date")]
        public DateTime? ResponseDate { get; set; }

        [JsonProperty("request_date")]
        public DateTime? RequestDate { get; set; }

        [JsonProperty("serviceName")]
        public string ServiceName { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("xml_respons")]
        public List<GetEstelamRiXmlResponsItem> XmlResponse { get; set; }

        [JsonProperty("status")]
        public List<string> Status { get; set; }
        /// <summary>
        /// ???
        /// </summary>
        //[JsonProperty("xml_respons_decoded")]
        //public List<XDocument> XmlResponsDecoded { get; set; }
    }

    public class ReturnResult
    {
        public List<GetEstelamRiRequestEntryResult> Entry { get; set; }

        public DateTime? ResponseDate { get; set; }

        public DateTime? RequestDate { get; set; }

        public string ServiceName { get; set; }

        public string Message { get; set; }

        public List<GetEstelamRiXmlResponsItemResult> XmlResponse { get; set; }

        public List<string> Status { get; set; }

        public static ReturnResult Set(GetEstelamRiReturn getEstelamReturn)
        {
            if(getEstelamReturn is null)
                return null;
            return new ReturnResult
            {
                ResponseDate = getEstelamReturn.ResponseDate,
                RequestDate = getEstelamReturn.RequestDate,
                ServiceName = getEstelamReturn.ServiceName,
                Message= !string.IsNullOrWhiteSpace(getEstelamReturn.Message)  ? getEstelamReturn.Message : null,
                XmlResponse = getEstelamReturn.XmlResponse.AnyNotNull() ? getEstelamReturn.XmlResponse.Select(GetEstelamRiXmlResponsItemResult.Set).ToList() : new List<GetEstelamRiXmlResponsItemResult>(),
                Entry = getEstelamReturn.Request != null && getEstelamReturn.Request.EntryResponse.AnyNotNull() ? getEstelamReturn.Request.EntryResponse.Select(GetEstelamRiRequestEntryResult.Set).ToList() : new List<GetEstelamRiRequestEntryResult>(),
                Status = getEstelamReturn.Status.AnyNotNull()?getEstelamReturn.Status.ToList() : new List<string>(),
            };
        }
        
    }
}
