using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels
{        
    public class ContractResponse
    {
        [JsonProperty("organizationName")]
        public string OrganizationName { get; set; }        

        [JsonProperty("organizationType")]
        public string OrganizationType { get; set; }        

        [JsonProperty("contractNumber")]
        public string ContractNumber { get; set; }

        [JsonProperty("contractCurrency")]
        public string ContractCurrency { get; set; }        

        [JsonProperty("installmentsCurrency")]
        public string InstallmentsCurrency { get; set; }        

        [JsonProperty("customerRoleTilte")]
        public string CustomerRoleTilte { get; set; }

        [JsonProperty("customerRole")]
        public int? CustomerRole { get; set; }       

        [JsonProperty("expectedEndDate")]
        public string ExpectedEndDate { get; set; }

        [JsonProperty("instalmentAmount")]
        public decimal? InstalmentAmount { get; set; }

        [JsonProperty("paymentMethod")]
        public string PaymentMethod { get; set; }        

        [JsonProperty("negativeContractStatus")]
        public string NegativeContractStatus { get; set; }        

        [JsonProperty("outstandingAmount")]
        public decimal? OutstandingAmount { get; set; }

        [JsonProperty("overdueAmount")]
        public decimal? OverdueAmount { get; set; }

        [JsonProperty("paymentPeriodicity")]
        public string PaymentPeriodicity { get; set; }        

        [JsonProperty("phaseOfOperationTitle")]
        public string PhaseOfOperationTitle { get; set; }

        [JsonProperty("phaseOfOperation")]
        public int? PhaseOfOperation { get; set; }       

        [JsonProperty("purposeOfTheCredit")]
        public string PurposeOfTheCredit { get; set; }        

        [JsonProperty("accountingDate")]
        public string AccountingDate { get; set; }

        [JsonProperty("startDate")]
        public string StartDate { get; set; }

        [JsonProperty("totalAmount")]
        public decimal? TotalAmount { get; set; }

        [JsonProperty("typeOfFinancingTitle")]
        public string TypeOfFinancingTitle { get; set; }

        [JsonProperty("typeOfFinancing")]
        public int? TypeOfFinancing { get; set; }        

        [JsonProperty("typeofInstallments")]
        public string TypeofInstallments { get; set; }        

        [JsonProperty("realEndDate")]
        public string RealEndDate { get; set; }

        [JsonProperty("totalNumberOfInstallments")]
        public long? TotalNumberOfInstallments { get; set; }

        [JsonProperty("totalNumberOfOverdue")]
        public long? TotalNumberOfOverdue { get; set; }

        [JsonProperty("totalNumberOfOutstanding")]
        public long? TotalNumberOfOutstanding { get; set; }

        [JsonProperty("guarantees")]
        public List<GuaranteeResponse> Guarantees { get; set; }

        [JsonProperty("relatedPersons")]
        public List<RelatedPersonResponse> RelatedPersons { get; set; }

        [JsonProperty("repayments")]
        public List<RepaymentResponse> Repayments { get; set; }
    }     
}
