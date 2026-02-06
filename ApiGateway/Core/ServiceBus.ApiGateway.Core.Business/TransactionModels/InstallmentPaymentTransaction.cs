using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class InstallmentPaymentTransaction : TransactionObject
    {
        public long Amount { get; set; }
        public string SourceAccount { get; set; }
        public string ContractNumber { get; set; }
        public string ContractAccountNumber { get; set; }

        public string TransactionId { get; set; }
        public string EffectiveDate { get; set; }
        public string FileNumber { get; set; }
        public string Type { get; set; }
        public string TransactionCode { get; set; }
        public string Location { get; set; }


        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public string DocumentNumber { get; set; }
        public string TrackerId { get; set; }
    }
}
