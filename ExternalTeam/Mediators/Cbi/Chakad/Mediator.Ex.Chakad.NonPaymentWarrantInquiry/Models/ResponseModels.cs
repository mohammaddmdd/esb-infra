using Mediator.Ex.Chakad.NonPaymentWarrantInquiry.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.NonPaymentWarrantInquiry.Models
{
    #region SuccessResponse
    public class SuccessResponse
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("serialNo")]
        public string SerialNo { get; set; }

        [JsonProperty("seriesNo")]
        public string SeriesNo { get; set; }

        [JsonProperty("chain")]
        public List<ChainResponse> Chain { get; set; }
    }
    #endregion


    #region FailedResponse
    public class FailedResponseBase
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }
    public class FailedResponse : FailedResponseBase
    {

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }
    public class FailedValidationResponse : FailedResponseBase
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
    #endregion
}
