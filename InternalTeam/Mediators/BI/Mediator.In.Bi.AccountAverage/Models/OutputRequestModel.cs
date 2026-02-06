using System.Collections.Generic;

namespace Mediator.In.Bi.AccountAverage.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> Create(InputRequestModel inputRequest)
        {
            var query = new Dictionary<string, string>();

            query.Add("V_DEPOSIT_NUMBER", inputRequest.DepositNumber);
            query.Add("V_DATE_F", inputRequest.FromDate.Replace("/", null));
            query.Add("V_DATE_T", inputRequest.ToDate.Replace("/", null));

            return query;
        }
    }
}