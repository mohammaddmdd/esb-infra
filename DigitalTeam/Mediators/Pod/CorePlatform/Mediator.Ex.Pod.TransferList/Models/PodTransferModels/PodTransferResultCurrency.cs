using Mediator.Ex.Pod.TransferList.Models.ResponseModels;

namespace Mediator.Ex.Pod.TransferList.Models.PodTransferModels
{
    public class PodTransferResultCurrency
    {
        public string Name { get; set; }

        public string Code { get; set; }


        internal static PodTransferResultCurrency Create(ResponseCurrency data)
        {
            if (data == null) return null;

            return new PodTransferResultCurrency
            {
                Name = data.Name,
                Code = data.Code
            };
        }
    }
}
