using System;
using System.Collections.Generic;
using System.Text;

namespace TransactionService.DomainModels
{
    public class DomainReverseJobInfo
    {
        public int RetryCount { get; set; }
        public string TransactionId { get; set; }
    }
}
