using Newtonsoft.Json;

namespace Mediator.Ex.Iran.Insurance.InstallmentInquiry.Models.SubModels
{
    public class ResultData
    {
        public string Amount { get; set; }

        public string Banks { get; set; }

        public string ControlCodeResult { get; set; }

        public string Description { get; set; }

        public string InstallmentDate { get; set; }

        public string InsuredName { get; set; }

        public string MobilePhoneNo { get; set; }

        public string PaymentStatus { get; set; }

        public string PolicyNumber { get; set; }

        public decimal? ReferenceId { get; set; }

        public static ResultData Set(Response response)
        {
            if (response?.ResultData is null)
                return null;

            return new ResultData
            {
                Amount = response.ResultData.Amount,
                Banks = response.ResultData.Banks,
                ControlCodeResult = response.ResultData.ControlCodeResult,
                Description = response.ResultData.Description,
                InstallmentDate = response.ResultData.InstallmentDate,
                InsuredName = response.ResultData.InsuredName,
                MobilePhoneNo = response.ResultData.MobilePhoneNo,
                PaymentStatus = response.ResultData.PaymentStatus,
                PolicyNumber = response.ResultData.PolicyNumber,
                ReferenceId = response.ResultData.ReferenceId
            };
        }
    }

    public class ResponseResultData
    {
        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("banks")]
        public string Banks { get; set; }

        [JsonProperty("controlCodeResult")]
        public string ControlCodeResult { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("installmentDate")]
        public string InstallmentDate { get; set; }

        [JsonProperty("insuredName")]
        public string InsuredName { get; set; }

        [JsonProperty("mobilePhoneNo")]
        public string MobilePhoneNo { get; set; }

        [JsonProperty("paymentStatus")]
        public string PaymentStatus { get; set; }

        [JsonProperty("policyNumber")]
        public string PolicyNumber { get; set; }

        [JsonProperty("referenceId")]
        public decimal? ReferenceId { get; set; }
    }
}
