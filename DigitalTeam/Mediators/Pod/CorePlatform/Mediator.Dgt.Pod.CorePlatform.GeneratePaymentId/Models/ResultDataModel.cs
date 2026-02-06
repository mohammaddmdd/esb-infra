using Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public long? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultChequeDeposit> Result { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;
            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = response.Result?.Select(e => ResultChequeDeposit.Create(e, logger)).ToList()
            };
        }
    }
}
