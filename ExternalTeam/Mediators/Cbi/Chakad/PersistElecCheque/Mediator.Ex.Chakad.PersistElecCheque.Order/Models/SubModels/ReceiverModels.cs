using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.PersistElecCheque.Order.Models.SubModels
{
    public class InputReceiver : InputUser, ICustomer
    {
        [Description("کد شهاب دریافت کننده")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string ShahabId { get; set; }
    }
}
