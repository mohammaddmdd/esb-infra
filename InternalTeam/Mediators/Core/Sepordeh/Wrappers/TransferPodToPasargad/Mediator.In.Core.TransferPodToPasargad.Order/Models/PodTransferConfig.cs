using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.TransferPodToPasargad.Order.Models
{
    internal class PodTransferConfig
    {
        public string TransferType { get; set; }
        public string ReceiverFullName { get; set; }
        public string TransactionType { get; set; }
        public string SourceBankCode { get; set; }
        public string SourceBankName { get; set; }
        public int IsCash { get; set; }

    }
}
