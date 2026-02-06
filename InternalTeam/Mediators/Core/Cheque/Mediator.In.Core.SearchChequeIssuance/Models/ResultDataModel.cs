using Mediator.In.Core.SearchChequeIssuance.Models.ResultModel;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchChequeIssuance.Models
{
    public class ResultData
    {
        public List<ResultChequeIssuance> ChequeIssuance { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ChequeIssuance = response.ApiChequeIssuanceRequestVO?.Select(ResultChequeIssuance.Create).ToList()
            };
        }
    }
}
