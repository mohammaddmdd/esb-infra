using Mediator.Ex.TaxPayer.BankTransactionRequest.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;
using System;

namespace Mediator.Ex.TaxPayer.BankTransactionRequest.Models
{
    public class Result
    {
        [JsonProperty("rfn")]
        public string Rfn { get; set; }

        [JsonProperty("nd")]
        public string Nd { get; set; }

        [JsonProperty("dd")]
        public string Dd { get; set; }

        [JsonProperty("dtl")]
        public List<ResultDetail> Dtl { get; set; }

        public static Result Create(InputRequest inputRequest, string rfn)
        {
            if (inputRequest is null)
                return null;

            return new Result
            {
                Rfn = rfn,
                Nd = inputRequest.Nd,
                Dd = inputRequest.Dd,
                Dtl = inputRequest.Data != null && inputRequest.Data.Any() ? inputRequest.Data.Select(ResultDetail.Create).ToList() : null
            };
        }

        public static Result CreateInvalidRequest(InputRequest inputRequest, string rfn, ResultDetail result)
        {
            if (inputRequest is null)
                return null;

            

            return new Result
            {
                Rfn = rfn,
                Nd = inputRequest.Nd,
                Dd = inputRequest.Dd,
                Dtl = new List<ResultDetail> { result }
            };
        }
    }
}
