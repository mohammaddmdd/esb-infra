using Mediator.Pichak.BatchBouncedStatusInquiry.Interfaces;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Pichak.BatchBouncedStatusInquiry.Models
{
    #region SeccessResponse
    public class Response
    {
        [JsonProperty("customerInfo")]
        public List<ResponseCustomerInfo> CustomerInfo { get; set; }
    }

    public class ResponseCustomerInfo
    {
        [Description("طلاعات هویتی مشتری")]
        [JsonProperty("customer")]
        public ResponseCustomer Customer { get; set; }

        [Description("اطلاعات چک های برگشتی")]
        [JsonProperty("bounced")]
        public ResponseBounced Bounced { get; set; }

        [Description("اطلاعات چک های رفع سوء اثر شده")]
        [JsonProperty("cleared")]
        public ResponseCleared Cleared { get; set; }

        [Description("طلاعات چک های منطبق با ماده 14")]
        [JsonProperty("onGoing")]
        public ResponseOnGoing OnGoing { get; set; }
    }

    public class ResponseCustomer
    {
        [Description("کد شناسایی مشتری")]
        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty("idType")]
        public int IdType { get; set; }
    }

    public class BaseResponseObject
    {
        [Description("جمع مبلغ")]
        [JsonProperty("sum")]
        public decimal? Sum { get; set; }
    }

    public class ResponseBounced : BaseResponseObject
    {
    }

    public class ResponseCleared : BaseResponseObject
    {
    }

    public class ResponseOnGoing : BaseResponseObject
    {
    }

    #endregion

    #region FailedResponse

    public class FailedResponse : IResponse
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class FailedValidationResponse : IResponse
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    #endregion
}
