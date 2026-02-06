using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class SatnaTransaction: BaseTransactionModel
    {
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
        public string Date { get; set; }
        public string UserReferenceNumber { get; set; }
        public string ErrorCode { get; set; }
        public bool IsAutoVerify { get; set; }
        public Nullable<DateTime> ActivationDateTime { get; set; }
        public Nullable<bool> IsDirectVerify { get; set; }
        public string Branch { get; set; }

    }
}
