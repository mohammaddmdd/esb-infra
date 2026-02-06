using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Models
{
   public class PersonInfo
    {
        [Description("کد ملی")]
        [JsonProperty("NationalId", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalId { get; set; }

        [Description("نوع شخص حقیقی ایرانی(غیرایرانی)/حقوقی ایرانی(غیرایرانی)")]
        [JsonProperty("PersonType", Required = Required.Always)]
        public int PersonType { get; set; }
    }
}
