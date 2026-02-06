using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Samat.RelationshipsV3.Models
{
    public interface IRequestBody {}
    public class InputRequest : IRequestBody
    {
        /// <summary>
        /// کد سمات
        /// </summary>
        public string SamatRequestNo { get; set; }
        
        /// <summary>
        /// نوع شخص
        /// شخص حقیقی: عدد 1 - شخص حقوقی: عدد 2
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long CustomerType { get; set; }
        /// <summary>
        /// شماره ملی شخص حقیقی یا شناسه ملی شخص حقوقی
        /// </summary>
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string NationalIdOrLegalId { get; set; }
        
        /// <summary>
        /// تاریخ تولد شخص حقیقی یا تاریخ ثبت شخص حقوقی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string BirthDateOrRegisterDate { get; set; }
    }
}
