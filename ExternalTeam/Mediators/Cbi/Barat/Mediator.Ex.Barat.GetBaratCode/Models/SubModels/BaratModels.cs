using Newtonsoft.Json;

namespace Mediator.Ex.Barat.GetBaratCode.Models.SubModels
{
    public class BaratResponse
    {
        [JsonProperty("baratNumber")]
        public string BaratNumber { get; set; }

        [JsonProperty("issuerNationalIdNumber")]
        public string IssuerNationalIdNumber { get; set; }

        [JsonProperty("issuerCustomerType")]
        public string IssuerCustomerType { get; set; }

        [JsonProperty("issuerNameAndFamily")]
        public string IssuernameAndFamily { get; set; }

        [JsonProperty("beneficiaryNationalIdNumber")]
        public string BeneficiaryNationalIdNumber { get; set; }

        [JsonProperty("beneficiaryCustomerType")]
        public string BeneficiaryCustomerType { get; set; }

        [JsonProperty("beneficiaryNameAndFamily")]
        public string BeneficiaryNameAndFamily { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("baratDueDate")]
        public string BaratDueDate { get; set; }

        [JsonProperty("baratStatus")]
        public string BaratStatus { get; set; }

        [JsonProperty("codeGenerationDateTime")]
        public string CodeGenerationDateTime { get; set; }

        [JsonProperty("codeGenerationReferenceId")]
        public string CodeGenerationReferenceId { get; set; }
    }

    public class BaratResult
    {
        public string BaratNumber { get; set; }

        public string IssuerNationalIdNumber { get; set; }

        public string IssuerCustomerType { get; set; }

        public string IssuernameAndFamily { get; set; }

        public string BeneficiaryNationalIdNumber { get; set; }

        public string BeneficiaryCustomerType { get; set; }

        public string BeneficiaryNameAndFamily { get; set; }

        public decimal? Amount { get; set; }

        public string BaratDueDate { get; set; }

        public string BaratStatus { get; set; }

        public string CodeGenerationDateTime { get; set; }

        public string CodeGenerationReferenceId { get; set; }

        public static BaratResult Create(BaratResponse barat)
        {
            if (barat is null)
                return null;

            return new BaratResult
            {
                Amount = barat.Amount,
                BaratStatus = barat.BaratStatus,
                BaratNumber = barat.BaratNumber,
                BaratDueDate = barat.BaratDueDate,
                IssuerCustomerType = barat.IssuerCustomerType,
                IssuernameAndFamily = barat.IssuernameAndFamily,
                IssuerNationalIdNumber = barat.IssuerNationalIdNumber,
                CodeGenerationDateTime = barat.CodeGenerationDateTime,
                BeneficiaryCustomerType = barat.BeneficiaryCustomerType,
                BeneficiaryNameAndFamily = barat.BeneficiaryNameAndFamily,
                CodeGenerationReferenceId = barat.CodeGenerationReferenceId,
                BeneficiaryNationalIdNumber = barat.BeneficiaryNationalIdNumber,                
            };
        }
    }
}
