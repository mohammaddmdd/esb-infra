
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Bi.AccountBalanceHistory.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> Create(InputRequestModel inputRequest)
        {
            var query = new Dictionary<string, string>();

            query.Add("FromDate", inputRequest.FromDate.Replace("/", null));
            query.Add("ToDate", inputRequest.ToDate.Replace("/", null));
            query.Add("AccountNo", inputRequest.DepositNumber);

            return query;
        }
    }
}
