using Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Models
{
    public class ResultData
    {
        public List<ResultDigitalAccount> DigitalDepositAccounts { get; set; }

        public int? Count { get; set; }

        public string ReferenceNumber { get; set; }

        public string Ott { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                DigitalDepositAccounts = response.DigitalAccounts?.Select(x => ResultDigitalAccount.Create(x, logger)).ToList()
            };
        }
    }
}