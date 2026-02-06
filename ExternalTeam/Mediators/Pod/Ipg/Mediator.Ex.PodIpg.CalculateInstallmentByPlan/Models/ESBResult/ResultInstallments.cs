using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultInstallments
    {
        public long? Id { get; set; }
        public long? Amount { get; set; }
        public long? RemainAmount { get; set; } 
        public long? InterestAmount { get; set; }
        public long? RemainInterestAmount { get; set; }
        public long? CommissionAmount { get; set; }
        public long? RemainCommissionAmount { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? DueDate { get; set; }
        public long? InstallmentId { get; set; }
        public string Status { get; set; }
        public List<ResultCustomerInvoice> RelatedInvoices { get; set; }
        public ResultLoanSrv LoanSrv { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? DeferredDate { get; set; }
    }
}
