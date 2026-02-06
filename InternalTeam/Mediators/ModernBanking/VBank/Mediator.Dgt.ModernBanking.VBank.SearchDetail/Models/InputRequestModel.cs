using Newtonsoft.Json;


//http://10.100.8.109:12801/api/v1/collateral/client-credentials/search-link
//http://10.100.8.109:12801/api/v1/collateral/client-credentials/search-detail
namespace Mediator.Dgt.ModernBanking.VBank.SearchDetail.Models
{
    public interface IRequestBody { }

    public class InputRequest : IRequestBody
    {
        /// <summary>
        /// شناسه یکتا بیزنیس
        /// </summary>
        /// 
        [JsonProperty(Required = Required.Always)]
        public int BusinessId { get; set; }

        /// <summary>
        /// کد پیگیری ارسال شده از سمت سرویس
        /// </summary>
        /// 
        [JsonProperty(Required = Required.Always)]
        public long TrackingCode { get; set; }
    }
}
