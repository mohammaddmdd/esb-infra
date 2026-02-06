using Newtonsoft.Json;

namespace Mediator.Ex.Sso.BankSign.Models
{
    public class OutputRequest
    {
        [JsonProperty("guid")]
        public string Guid { get; set; }

        /// <summary>
        /// شناسه درخواست
        /// </summary>
        [JsonProperty("request_id")]
        public string RequestId { get; set; }

        /// <summary>
        /// انواع شناسه درخواست
        /// </summary>
        [JsonProperty("request_type")]
        public string RequestType { get; set; }

        /// <summary>
        /// دیتا برای ساین
        /// </summary>
        [JsonProperty("data_to_be_signed")]
        public string DataToBeSigned { get; set; }

        /// <summary>
        /// توضیحات امضا ساین 
        /// </summary>
        [JsonProperty("data_to_be_displayed")]
        public string DataToBeDisplayed { get; set; }

        public static OutputRequest Create(string guid, string reqId, string reqType, InputRequest inputRequest)
        {
            if (string.IsNullOrWhiteSpace(guid) || string.IsNullOrWhiteSpace(reqId) || string.IsNullOrWhiteSpace(reqType) || inputRequest == null)
                return null;
            return new OutputRequest
            {
                Guid = guid,
                RequestId = reqId,
                RequestType = reqType,
                DataToBeSigned = inputRequest.DataToBeSigned,
                DataToBeDisplayed = inputRequest.DataToBeDisplayed
            };
        }
    }
}
