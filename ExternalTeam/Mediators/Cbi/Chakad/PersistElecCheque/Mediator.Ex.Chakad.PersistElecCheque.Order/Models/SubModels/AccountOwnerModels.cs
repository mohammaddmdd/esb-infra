using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.PersistElecCheque.Order.Models.SubModels
{
    public class InputAccountOwner : InputUser, ICustomer
    {
        [Description("کد شهاب مالک حساب عهده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }
    }
}
