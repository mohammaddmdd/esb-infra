using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResultModels;
using Microsoft.Extensions.Logging;
namespace Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultBlockInfo Result { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = ResultBlockInfo.Create(response.Result, logger)
            };
        }
    }
}
