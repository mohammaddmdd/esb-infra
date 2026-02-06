using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.InstallmentRepayment.Models
{
    public class ResultDataModel
    {
        public string TransactionCode { get; set; }

        public static ResultDataModel Create(string transactionCode)
        {
            return new ResultDataModel
            {
                TransactionCode = transactionCode
            };
        }
    }
}
