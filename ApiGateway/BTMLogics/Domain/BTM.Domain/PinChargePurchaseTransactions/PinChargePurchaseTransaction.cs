using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BTM.Domain.PinChargePurchaseTransactions
{
    public class PinChargePurchaseTransaction : BaseTransactionModel
    {
        public long ReferenceId { get; set; }
        public string NationalCode { get; set; }
        public int Count { get; set; }
        public int ProductId { get; set; }
        public string UserTid { get; set; }
        public string MobileNumber { get; set; }
        public string ErrorCode { get; set; }
        public string EChargeId { get; set; }
        public virtual List<PinChargeVoucher> PinChargeVouchers { get; set; }
    }
    public class PinChargeVoucher : BaseModel
    {
        [Key]
        public int Id { get; set; }
        public string Pin { get; set; }
        public string Serial { get; set; }
        [ForeignKey("PinChargePurchaseTransactionId")]
        public virtual PinChargePurchaseTransaction PinChargePurchaseTransaction { get; set; }
        public DateTime? BaseDateTime { get; set; }
    }
}
