namespace Mediator.Core.IssueDocument.Models
{
    public class InstallmentDetail : InputRequestModel
    {
        public InstallmentPaymentDetail MoreDetail { get; set; }
    }

    public class InstallmentPaymentDetail
    {
        public string ContractNumber { get; set; }
    }
}