using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Start.Models
{
    public class TransferTypeMapping
    {
        public string TransferType { get; set; }
        public string CoreAccountNumber { get; set; }
        public string CoreAccountType { get; set; }
        public string PodAccountNumber { get; set; }
        public string ToolId { get; set; }
        public string ToolCode { get; set; }

    }
    public enum TransferType
    {
        DEPOSITFINANCIAL,
        LOANPAYMENT,
        ISSUEINTERSET, 
        ISSUEPASARGADTOPOD

    }
}
