using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class ReceivePodInstallmentTransaction : TransactionObject
    {
        public long Amount { get; set; }
        public string SourceAccount { get; set; }
        public string InterestSourceAccount { get; set; }
        public string ContractNumber { get; set; }
        public string ContractAccountNumber { get; set; }

        public string TransactionId { get; set; }
        public string EffectiveDate { get; set; }
        public string FileNumber { get; set; }
        public string Type { get; set; }
        public string AssuranceSerials { get; set; }
        public string UsedCosts { get; set; }
        public string TransactionCode { get; set; }
        public string Location { get; set; }

        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }
}
