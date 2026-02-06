using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    public class TransactionAccToCardModel
    {
        public string SessionId { get; set; }

        public string ConfirmPassword { get; set; }

        public string OrderId { get; set; }

        public string AccountType { get; set; }

        public string SourceAccount { get; set; }

        public string DestinationCard { get; set; }

        public string DestinationAccountNumber { get; set; }

        public string ActDate { get; set; }

        public string ActTime { get; set; }

        public string Amount { get; set; }

        public string OptionalDescription { get; set; }

        public string SpecialNumber { get; set; }
    }
}
