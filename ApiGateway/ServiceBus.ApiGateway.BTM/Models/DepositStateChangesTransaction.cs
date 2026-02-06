using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class DepositStateChangesTransaction : BaseTransactionModel
    {
        public int Organization { get; set; }
        public string LetterNumber { get; set; }
        public int PersonType { get; set; }
        public string PersonCode { get; set; }
        public long BlockAmount { get; set; }
        public long BlockedAmount { get; set; }
        public string AccountNumber { get; set; }
        public string DueDate { get; set; }
        public string ErrorCode { get; set; }
        public string TransactionCode { get; set; }
        public string BlockLetterNumber { get; set; }
    }
}
