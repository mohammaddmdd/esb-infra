using System.Collections.Generic;
using Mediator.Ex.Pod.TransferList.Models.ResultModels;

namespace Mediator.Ex.Pod.TransferList.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int Count { get; set; }

        public string Ott { get; set; }

        public List<PodTransferResultTransferTransaction> TransferTransaction { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                TransferTransaction = PodTransferResultTransferTransaction.Create(response.Result)
            };
        }
    }
}
