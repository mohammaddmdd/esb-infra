using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultRoot
    {
        public long? Id { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? CreationDate { get; set; }
        public long? PrimaryAmount { get; set; }
        public List<ResultInstallments> Installments { get; set; }
        public List<ResultPreSettlements> PreSettlements { get; set; }
        public long? TotalAmount { get; set; }
        public long? GuarantorAmount { get; set; }
        public string UniqueNumber { get; set; }
        public string StatusCode { get; set; }
        public ResultBusiness Business { get; set; }
        public ResultDestUser User { get; set; }
        public ResultPrepaidInvoice PreSettlementInvoice { get; set; }
        public bool? Active { get; set; }
        public string BillNumber { get; set; }
        public string PersianCreationDate { get; set; }
        public ResultPrepaidInvoice PrepaidInvoice { get; set; }
        public ResultPrepaidInvoice SubjectInvoice { get; set; }//left behind
        public ResultPlan Plan { get; set; }
        public ResultContract Contract { get; set; }
        public string AssuranceNumber { get; set; }
        public string AssuranceIdentifier { get; set; }
        public string ClearInstallmentToolId { get; set; }
        public string ClearInstallmentToolCode { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? SettledDate { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? CanceledDate { get; set; }
        public ResultTransferToFollowerSrv TransferToFollowerSrv { get; set; }//{12}
        public string BreathingPeriodType { get; set; }
        public long? BreathingPeriodCount { get; set; }
        public bool? CreatedOffline { get; set; }
        public decimal? TotalPreSettlementAmount { get; set; }
        public string PaymentNumber { get; set; }
        public long? ExtendedCount { get; set; }
        public string BankLoanAccountNumber { get; set; }
        public ResultCommissionInvoice CommissionInvoice { get; set; }
        public ResultCreditCardPaymentDetailSrv CreditCardPaymentDetailSrv { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? LastSyncDate { get; set; }
    }
}
