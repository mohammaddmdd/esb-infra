using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels
{
    #region Response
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
        public int? TotalNumberOfInstallments { get; set; }

        [JsonProperty("totalNumberOfOverdue")]
        public int? TotalNumberOfOverdue { get; set; }

        [JsonProperty("totalNumberOfOutstanding")]
        public int? TotalNumberOfOutstanding { get; set; }

        [JsonProperty("guarantees")]
        public List<GuaranteeResponse> Guarantees { get; set; }

        [JsonProperty("relatedPersons")]
        public List<RelatedPersonResponse> RelatedPersons { get; set; }

        [JsonProperty("repayments")]
        public List<RepaymentResponse> Repayments { get; set; }
    }
    #endregion

    #region Result
    public class ContractResult
    {
        public string OrganizationName { get; set; }
        public string OrganizationType { get; set; }
        public string ContractNumber { get; set; }
        public string ContractCurrency { get; set; }
        public string InstallmentsCurrency { get; set; }
        public string CustomerRoleTitle { get; set; }
        public int? CustomerRole { get; set; }
        public string ExpectedEndDate { get; set; }
        public decimal? InstalmentAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string NegativeContractStatus { get; set; }
        public decimal? OutstandingAmount { get; set; }
        public decimal? OverdueAmount { get; set; }
        public string PaymentPeriodicity { get; set; }
        public string PhaseOfOperationTitle { get; set; }
        public int? PhaseOfOperation { get; set; }
        public string PurposeOfTheCredit { get; set; }
        public string AccountingDate { get; set; }
        public string StartDate { get; set; }
        public decimal? TotalAmount { get; set; }
        public string TypeOfFinancingTitle { get; set; }
        public int? TypeOfFinancing { get; set; }
        public string TypeofInstallments { get; set; }
        public string RealEndDate { get; set; }
        public int? TotalNumberOfInstallments { get; set; }
        public int? TotalNumberOfOverdue { get; set; }
        public int? TotalNumberOfOutstanding { get; set; }
        public List<GuaranteeResult> Guarantees { get; set; }
        public List<RelatedPersonResult> RelatedPersons { get; set; }
        public List<RepaymentResult> Repayments { get; set; }

        public static ContractResult Set(ContractResponse contractResponse)
        {
            if (contractResponse is null)
                return null;

            return new ContractResult()
            {
                AccountingDate = contractResponse.AccountingDate,
                ContractCurrency = contractResponse.ContractCurrency,
                ContractNumber = contractResponse.ContractNumber,
                CustomerRole = contractResponse.CustomerRole,
                CustomerRoleTitle = contractResponse.CustomerRoleTilte,
                ExpectedEndDate = contractResponse.ExpectedEndDate,
                InstallmentsCurrency = contractResponse.InstallmentsCurrency,
                InstalmentAmount = contractResponse.InstalmentAmount,
                NegativeContractStatus = contractResponse.NegativeContractStatus,
                OrganizationName = contractResponse.OrganizationName,
                OrganizationType = contractResponse.OrganizationType,
                OutstandingAmount = contractResponse.OutstandingAmount,
                OverdueAmount = contractResponse.OverdueAmount,
                PaymentMethod = contractResponse.PaymentMethod,
                PaymentPeriodicity = contractResponse.PaymentPeriodicity,
                PhaseOfOperation = contractResponse.PhaseOfOperation,
                PhaseOfOperationTitle = contractResponse.PhaseOfOperationTitle,
                PurposeOfTheCredit = contractResponse.PurposeOfTheCredit,
                RealEndDate = contractResponse.RealEndDate,
                StartDate = contractResponse.StartDate,
                TotalAmount = contractResponse.TotalAmount,
                TotalNumberOfInstallments = contractResponse.TotalNumberOfInstallments,
                TotalNumberOfOutstanding = contractResponse.TotalNumberOfOutstanding,
                TotalNumberOfOverdue = contractResponse.TotalNumberOfOverdue,
                TypeOfFinancing = contractResponse.TypeOfFinancing,
                TypeOfFinancingTitle = contractResponse.TypeOfFinancingTitle,
                TypeofInstallments = contractResponse.TypeofInstallments,
                Guarantees = contractResponse.Guarantees != null && contractResponse.Guarantees.Any() ? contractResponse.Guarantees.Select(GuaranteeResult.Set).ToList() : null,
                RelatedPersons = contractResponse.RelatedPersons != null && contractResponse.RelatedPersons.Any() ? contractResponse.RelatedPersons.Select(RelatedPersonResult.Set).ToList() : null,
                Repayments = contractResponse.Repayments != null && contractResponse.Repayments.Any() ? contractResponse.Repayments.Select(RepaymentResult.Set).ToList() : null
            };
        }
    }
    #endregion
}
