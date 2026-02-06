using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models
{
    public class Response
    {
        [JsonProperty("serviceRsCode")]
        public string ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("parentCardAccountGroupCode")]
        public long? ParentCardAccountGroupCode { get; set; }

        [JsonProperty("cardAccCycleStartType")]
        public long? CardAccCycleStartType { get; set; }

        [JsonProperty("isActive")]
        public bool? IsActive { get; set; }

        [JsonProperty("forRegisterCardAccReqSvc")]
        public bool? ForRegisterCardAccReqSvc { get; set; }

        [JsonProperty("contractTypes")]
        public string ContractTypes { get; set; }

        [JsonProperty("cmsProductTypeVO")]
        public ResponseCmsProductType CmsProductType { get; set; }

        [JsonProperty("interestProfileVO")]
        public ResponseInterestProfile InterestProfile { get; set; }

        [JsonProperty("debtorProfileVO")]
        public ResponseDebtorProfile DebtorProfile { get; set; }

        [JsonProperty("creditProfileVO")]
        public ResponseCreditProfile CreditProfile { get; set; }

        [JsonProperty("feeProfileValueObject")]
        public ResponseFeeProfile FeeProfileValueObject { get; set; }

        [JsonProperty("paymentProfileValueObject")]
        public ResponsePaymentProfile PaymentProfileValueObject { get; set; }

        [JsonProperty("supportDepositProfileVO")]
        public ResponseSupportDepositProfile SupportDepositProfile { get; set; }
    }
}
