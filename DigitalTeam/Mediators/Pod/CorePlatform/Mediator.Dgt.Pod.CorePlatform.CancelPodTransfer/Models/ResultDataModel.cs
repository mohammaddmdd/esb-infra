using Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public long? Count { get; set; }

        public string Ott { get; set; }

        //public List<ResultTransfer> TransferTransactionData { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                //TransferTransactionData = response.Result?.Select(ResultTransfer.Create).ToList()
            };
        }
    }
}