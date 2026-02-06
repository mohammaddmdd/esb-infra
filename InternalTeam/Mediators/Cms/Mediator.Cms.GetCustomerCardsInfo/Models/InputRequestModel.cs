using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Cms.GetCustomerCardsInfo.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerNumber { get; set; }
        public bool? LoadCustomerDeposits { get; set; }
        public string DepositNumber { get; set; }
        public string NationalId { get; set; }
        public bool? SearchByCardOwner { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")] 
        public string CardType { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ProviderType { get; set; }
        public string UserId { get; set; } 


    }
}
