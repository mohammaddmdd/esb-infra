using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Cms.GetCustomerCardsList.Models
{
    public interface IRequestBody { }

    internal class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalCode { get; set; }

        public bool? SearchByCardOwner { get; set; }
        public List<string> CardTypes { get; set; }
        public string UserId { get; set; }
        public string ProviderType { get; set; }
       
    }
}