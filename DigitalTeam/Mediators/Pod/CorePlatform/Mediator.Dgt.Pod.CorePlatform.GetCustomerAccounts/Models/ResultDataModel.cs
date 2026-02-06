using Mediator.Dgt.PodDgt.GetCustomerAccounts.Models;
using Mediator.Dgt.PodDgt.GetCustomerAccounts.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.GetCustomerAccounts.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultCustomerAccounts> CustomerAccounts { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                CustomerAccounts = response.Result?.Select(x => ResultCustomerAccounts.Create(x, logger)).ToList()
            };
        }
    }
}
