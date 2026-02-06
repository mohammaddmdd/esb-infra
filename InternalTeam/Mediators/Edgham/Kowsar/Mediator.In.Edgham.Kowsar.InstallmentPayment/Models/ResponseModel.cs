using System.Collections.Generic;

namespace Mediator.In.Edgham.Kowsar.InstallmentPayment.Models
{
    public class ResponseModel
    {
        public int OperationStatusCode { get; set; }
        public string MessagePersian { get; set; }
        public string MessageEnglish { get; set; }
        public string Uid { get; set; }
        public ContractInfo ContractInfo { get; set; }

    }

    public class ContractInfo
    {
        public string ContractNumber { get; set; }
        public string BranchCodeRecipientInstallment { get; set; }
        public string NumberOfPaymentInstallments { get; set; }
        public string TotalPayments { get; set; }
        public string ContractAccountNumber { get; set; }
        public string DucumentNumber { get; set; }
        public string TotalAmountReceived { get; set; }
        public string PrincipalAmount { get; set; }
        public string DelayPenaltyAmount { get; set; }
        public string MinimumDelayPenaltyAmount { get; set; }
        public string GovernmentShareProfit { get; set; }
        public string LoanType { get; set; }
        public string CustomerName { get; set; }
        public string LoanAmount { get; set; }
        public string BalanceDebtOfPrincipal { get; set; }
        public string BalanceDebtOfProfit { get; set; }
        public string BalanceDebtOfPenalty { get; set; }
        public string AmountOfProfitDiscounts { get; set; }
        public string AmountOfDeferredInstallments { get; set; }
        public string NumberOfDeferredInstallments { get; set; }
        public string MaturityDateOfFirstUnpaidInstallment { get; set; }
        public string InstallmentNumberFrom { get; set; }
        public string InstallmentNumberTo { get; set; }
        public string InstallmentNotFullGetTo { get; set; }
        public string NumberOfTotalInstallments { get; set; }
        public string NumberOfPaymentInstallmentsPaid { get; set; }
        public ContractType ContractType { get; set; }
        public string AccountNumberAvailableAmount { get; set; }
        public List<ErrorMessage> ErrorMessageList { get; set; }
        public string ProfitAmount { get; set; }

    }

    public class ErrorMessage
    {
        public string ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
    }

    public class ContractType
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}