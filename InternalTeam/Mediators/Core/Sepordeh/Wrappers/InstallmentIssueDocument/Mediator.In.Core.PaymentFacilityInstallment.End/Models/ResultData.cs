using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.PaymentFacilityInstallment.End.Models
{
    public  class ResultData
    {
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }


        public static ResultData Create(ResultIssueDocument resultIssue)
        {
            return new ResultData()
            {
                TransactionId = resultIssue.TransactionId,
                TransactionDate = resultIssue.Transactiondate,
                TransactionCode = resultIssue.TransactionCode,
                DocumentNumber = resultIssue.DocumentNumber,
            };
        }
    }
}
