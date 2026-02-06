using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.UnblockDepositWithoutAmountPhoenix.Start.Models
{
    public class ResultDataModel
    {
        public string TransactionDate { get; set; }

        public ResultDataModel(string transactionDate)
        {
            TransactionDate = transactionDate?.ToPersianDateWithFormat("yyyy/MM/dd-HH:mm.ss.fff");
        }
    }
}
