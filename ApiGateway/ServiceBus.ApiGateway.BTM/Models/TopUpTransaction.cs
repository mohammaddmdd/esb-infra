using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class TopUpTransaction : BaseTransactionModel
    {
        public string RefillTransactionId { get; set; }
        public string Amount { get; set; }
        public string MobileNumber { get; set; }
        public string TransactionDate { get; set; }
        public string ChargeType { get; set; }
        public string TerminalType { get; set; }
        public string TerminalName { get; set; }
        public string ErrorCode { get; set; }
        //for Topup RayanMehr
        public string EchargeId { get; set; }
        public string UserTid { get; set; }
        public string ReferenceId { get; set; }

    }
}
