using Newtonsoft.Json;

namespace Mediator.Ex.Samsonite.InquiryIban.Models.SubModels
{
    public class ResponseData
    {
        //شبا
        [JsonProperty("iban")]
        public string Iban { get; set; }

        //نام دارنده حساب
        [JsonProperty("fullName")]
        public string FullName { get; set; }

        //شرح حساب
        [JsonProperty("accountComment")]
        public string AccountComment { get; set; }

        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }
    }
}
