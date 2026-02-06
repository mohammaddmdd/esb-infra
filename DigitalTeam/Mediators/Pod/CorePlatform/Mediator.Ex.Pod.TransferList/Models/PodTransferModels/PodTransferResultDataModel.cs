using System.Linq;

namespace Mediator.Ex.Pod.TransferList.Models.PodTransferModels
{
    public class PodTransferResultData
    {
        public string ReferenceNumber { get; set; }

        public int Count { get; set; }

        public string Ott { get; set; }

        public PodTransferResultTransferTransaction TransferTransaction { get; set; }

        public static PodTransferResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new PodTransferResultData
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                TransferTransaction = PodTransferResultTransferTransaction.Create(response.Result?.FirstOrDefault())
            };
        }
    }
}
