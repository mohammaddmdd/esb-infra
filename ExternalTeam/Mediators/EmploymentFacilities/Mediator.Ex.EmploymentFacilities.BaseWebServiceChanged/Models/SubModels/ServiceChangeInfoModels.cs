
using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.BaseWebServiceChanged.Models.SubModels
{
    public class ServiceChangeInfoResponse
    {
        [JsonProperty("webServiceName")]
        public string WebServiceName { get; set; }

        [JsonProperty("isChanged")]
        public bool? IsChanged { get; set; }
    }

    public class ServiceChangeInfoResult
    {
        public string WebServiceName { get; set; }

        public bool? IsChanged { get; set; }

        public static ServiceChangeInfoResult Set(ServiceChangeInfoResponse response)
        {
            if (response is null)
                return null;

            return new ServiceChangeInfoResult
            {
                WebServiceName = response.WebServiceName,
                IsChanged = response.IsChanged
            };
        }
    }
}
