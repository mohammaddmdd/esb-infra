using Newtonsoft.Json;

namespace Test.Unit.Mediators.Sso.Models
{
    public class OutputRequestTest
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

        public static OutputRequestTest Create(string guid, string reqId, string reqType, InputRequestTest inputRequest)
        {
            if (string.IsNullOrWhiteSpace(guid) || string.IsNullOrWhiteSpace(reqId) || string.IsNullOrWhiteSpace(reqType) || inputRequest == null)
                return null;
            return new OutputRequestTest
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
