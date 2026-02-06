using Mediator.Pichak.TransfersChain.Interfaces;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Pichak.TransfersChain.Models
{

    #region SeccessResponse

    public class Response
    {
        [Description("اطلاعات هویتی افراد موجود در زنجیره انتقالات")]
        [JsonProperty("chain")]
        public List<ResponseChain> Chain { get; set; }
    }

    public class ResponseChain
    {
        [Description("اطلاعات هویتی فرد/افراد موجود در یک زنجیره")]
        [JsonProperty("customers")]
        public List<ResponseCustomer> Customers { get; set; }
        
        [Description("نوع شخص")]
        [JsonProperty("roleType")]
        public int? RoleType { get; set; }
    }

    public class ResponseCustomer
    {
        [Description("نام مشتری ذینفع در زنجیره انتقالات چک")]
        [JsonProperty("name")]
        public string Name { get; set; }

        [Description("کد شهاب مشتری ذینفع در زنجیره")]
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [Description("کد شناسایی دارنده چک")]
        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty("idType")]
        public int? IdType { get; set; }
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
