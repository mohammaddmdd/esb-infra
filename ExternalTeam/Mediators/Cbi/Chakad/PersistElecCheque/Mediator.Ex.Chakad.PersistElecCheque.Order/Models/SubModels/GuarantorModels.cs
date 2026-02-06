using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.PersistElecCheque.Order.Models.SubModels
{
    public class InputGuarantor : InputUser, ICustomer
    {
        [Description("کد شهاب ضمانت کننده")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string ShahabId { get; set; }
    }
}
