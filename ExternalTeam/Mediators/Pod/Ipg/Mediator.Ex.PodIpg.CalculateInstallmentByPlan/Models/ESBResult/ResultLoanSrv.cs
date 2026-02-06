namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultLoanSrv
    {
        public long? Id { get; set; }
        public ResultCommissionInvoice SubjectInvoice { get; set; }
        public ResultGrantor Grantor { get; set; }
        public ResultContract Contract { get; set; }
    }
}
