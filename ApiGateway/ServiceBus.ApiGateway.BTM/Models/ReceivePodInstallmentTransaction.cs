using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class ReceivePodInstallmentTransaction : BaseTransactionModel
    {
        public long Amount { get; set; }
        public string SourceAccount { get; set; }
        public string TransactionCode { get; set; }
        public string EffectiveDate { get; set; }
        public string FileNumber { get; set; }
        public string Type { get; set; }
        public string ErrorCode { get; set; }
        public string AssuranceSerials { get; set; }
        public string UsedCosts { get; set; }


    }
}