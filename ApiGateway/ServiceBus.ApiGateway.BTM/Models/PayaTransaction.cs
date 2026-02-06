using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class PayaTransaction : BaseTransactionModel
    {

        public string TransferMoneyBillNumber { get; set; }
        public string EndToEndId { get; set; }
        public string CustomerNumber { get; set; }
        public string DestinationIBAN { get; set; }
        public string NationalCode { get; set; }
        public string Amount { get; set; }
        public string SourceDepositNumber { get; set; }
        public string DepositIBAN { get; set; }
        public string TransactionCode { get; set; }
        public string SpecialNumber { get; set; }
        public string FullName { get; set; }
        public string AccountType { get; set; }
        public string DestAccount { get; set; }
        public string ShaparakTrackingNumber { get; set; }
        public string ShaparakReferenceNumber { get; set; }
        public string Error { get; set; }
        public string ErrorCode { get; set; }
        public bool IsAutoVerify { get; set; }
        public int Status { get; set; }
        public string Description { get; set; }
        public Nullable<DateTime> ActivationDateTime { get; set; }
        public Nullable<bool> IsDirectVerify { get; set; }
        public string Branch { get; set; }

    }
}
