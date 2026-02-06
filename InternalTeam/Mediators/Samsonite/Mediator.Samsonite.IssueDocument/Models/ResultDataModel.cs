using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Samsonite.IssueDocument.Models
{
    internal class ResultDataModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string Transactiondate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
    }
}
