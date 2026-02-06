using Mediator.Ex.Pod.PodTransfer.Models.ResponseModels;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResultModels
{
    public class ResultData
    {
        public ResultTransferTransaction TransferTransaction { get; set; }

        public string ReferenceNumber { get; set; }

        public int Count { get; set; }

        public string Ott { get; set; }

        internal static ResultData Create(Response response) 
        {
            if (response == null) return null;

            return new ResultData() 
            {
                ReferenceNumber = response.ReferenceNumber,
                Count =response.Count,
                Ott=response.Ott,
                TransferTransaction= ResultTransferTransaction.Create(response.Result)
            };
        }
    }
}
