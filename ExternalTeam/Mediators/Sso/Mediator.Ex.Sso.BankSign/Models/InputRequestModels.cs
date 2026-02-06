using Mediator.Ex.Sso.BankSign.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sso.BankSign.Models
{
    public class InputRequest
    {
        /// <summary>
        /// داده رشته را قبول می کند و برابر با داده ای می باشد که نیاز است امضای بانک بر روی آن اعمال گرد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DataToBeSigned { get; set; }

        /// <summary>
        /// داده رشته را قبول می کند و برابر با شرح داده ای می باشد که نیاز است امضای بانک بر روی آن اعمال گردد.
        /// </summary>
        public string DataToBeDisplayed { get; set; }

        public string ClientInfo { get; set; }
    }
    public class OAuthTokenInputRequest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public ResultDataOAuthToken ResultData { get; set; }
    }
}
