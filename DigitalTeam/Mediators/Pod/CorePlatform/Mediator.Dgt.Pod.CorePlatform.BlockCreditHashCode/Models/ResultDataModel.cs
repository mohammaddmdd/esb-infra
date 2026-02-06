using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models
{
    public class ResultData
    {

        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultBlockCredit> Result { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;


            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = response.Result?.Select(x => ResultBlockCredit.Create(x, logger)).ToList()
            };


        }
    }
}
