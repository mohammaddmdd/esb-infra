using System.Collections.Generic;
using Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models.SubModels;

namespace Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models
{
    public class Result
    {
        public long? Bs { get; set; }

        public string Nd { get; set; }

        public string Dd { get; set; }

        public List<ResultData> Data { get; set; }

        public static Result Set(InputRequest inputRequest , List<ResultData> resultDatas )
        {
            return new Result
            {
                Bs = inputRequest.Bs,
                Nd = inputRequest.Nd,
                Dd = inputRequest.Dd,
                Data = resultDatas,
            };
        }
    }
}
