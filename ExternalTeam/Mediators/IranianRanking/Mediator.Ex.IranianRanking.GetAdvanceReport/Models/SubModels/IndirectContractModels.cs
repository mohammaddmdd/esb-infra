using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels
{
    public class IndirectContractResult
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
        public long? TotalNumberOfInstallments { get; set; }
        public long? TotalNumberOfOverdue { get; set; }
        public long? TotalNumberOfOutstanding { get; set; }
        public List<GuaranteeResult> Guarantees { get; set; }
        public List<RelatedPersonResult> RelatedPeople { get; set; }
        public List<RepaymentResult> Repayments { get; set; }

        public static IndirectContractResult Set(ContractResponse contractResponse)
        {
            if (contractResponse is null)
                return null;

            return new IndirectContractResult()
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
                RelatedPeople = contractResponse.RelatedPersons != null && contractResponse.RelatedPersons.Any() ? contractResponse.RelatedPersons.Select(RelatedPersonResult.Set).ToList() : null,
                Repayments = contractResponse.Repayments != null && contractResponse.Repayments.Any() ? contractResponse.Repayments.Select(RepaymentResult.Set).ToList() : null
            };
        }
    }
}
