using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultCommissionInvoice
    {
        public long? Id { get; set; }
        public decimal? PayableAmount { get; set; }
        public string BillNumber { get; set; }
        public string UniqueNumber { get; set; }
        public string Description { get; set; }
        public ResultBusiness Business { get; set; }
        public ResultDestUser UserSrv { get; set; }
    }
}