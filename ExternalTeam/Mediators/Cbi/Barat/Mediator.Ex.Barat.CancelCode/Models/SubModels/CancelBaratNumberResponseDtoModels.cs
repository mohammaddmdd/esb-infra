using Newtonsoft.Json;

namespace Mediator.Ex.Barat.CancelCode.Models.SubModels
{
    public class CancelBaratNumberResponse
    {
        [JsonProperty("baratNumber")]
        public string BaratNumber { get; set; }

        [JsonProperty("issuerNationalIdNumber")]
        public string IssuerNationalIdNumber { get; set; }

        [JsonProperty("issuerCustomerType")]
        public string IssuerCustomerType { get; set; }

        [JsonProperty("issuerNameAndFamily")]
        public string IssuerNameAndFamily { get; set; }

        [JsonProperty("beneficiaryNationalIdNumber")]
        public string BeneficiaryNationalIdNumber { get; set; }

        [JsonProperty("beneficiaryCustomerType")]
        public string BeneficiaryCustomerType { get; set; }

        [JsonProperty("beneficiaryNameAndFamily")]
        public string BeneficiaryNameAndFamily { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("baratDueDate")]
        public string BaratDueDate { get; set; }

        [JsonProperty("baratStatus")]
        public string BaratStatus { get; set; }

        [JsonProperty("codeGenerationDateTime")]
        public string CodeGenerationDateTime { get; set; }

        [JsonProperty("codeCanceledDateTime")]
        public string CodeCanceledDateTime { get; set; }

        [JsonProperty("codeCancelReferenceId")]
        public string CodeCancelReferenceId { get; set; }
    }

    public class CancelBaratNumberResult
    {
        public string BaratNumber { get; set; }
                
        public string IssuerNationalIdNumber { get; set; }

        public string IssuerCustomerType { get; set; }

        public string IssuerNameAndFamily { get; set; }

        public string BeneficiaryNationalIdNumber { get; set; }

        public string BeneficiaryCustomerType { get; set; }

        public string BeneficiaryNameAndFamily { get; set; }

        public long? Amount { get; set; }

        public string BaratDueDate { get; set; }

        public string BaratStatus { get; set; }

        public string CodeGenerationDateTime { get; set; }

        public string CodeCanceledDateTime { get; set; }

        public string CodeCancelReferenceId { get; set; }

        public static CancelBaratNumberResult Create(CancelBaratNumberResponse res)
        {
            if(res is null)
                return null;
            return new CancelBaratNumberResult
            {
                BaratNumber = res.BaratNumber,
                IssuerNationalIdNumber = res.IssuerNationalIdNumber,
                IssuerCustomerType = res.IssuerCustomerType,
                IssuerNameAndFamily = res.IssuerNameAndFamily,
                BeneficiaryNationalIdNumber = res.BeneficiaryNationalIdNumber,
                BeneficiaryCustomerType = res.BeneficiaryCustomerType,
                BeneficiaryNameAndFamily = res.BeneficiaryNameAndFamily,
                BaratDueDate = res.BaratDueDate,
                BaratStatus = res.BaratStatus,  
                CodeCanceledDateTime = res.CodeCanceledDateTime,
                CodeCancelReferenceId = res.CodeCancelReferenceId,
                CodeGenerationDateTime = res.CodeGenerationDateTime,
                Amount = res.Amount,

            };

        }
    }
}
