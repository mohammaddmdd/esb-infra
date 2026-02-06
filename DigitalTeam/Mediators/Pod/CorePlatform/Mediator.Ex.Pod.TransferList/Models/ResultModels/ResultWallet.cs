using Mediator.Ex.Pod.TransferList.Models.ResponseModels;

namespace Mediator.Ex.Pod.TransferList.ResultModels
{
    public class PodTransferResultWallet
    {
        public string Name { get; set; }

        public string Code { get; set; }

        internal static PodTransferResultWallet Create(ResponseWalletSrv data)
        {
            if (data == null) return null;

            return new PodTransferResultWallet
            {
                Name = data.Name,
                Code = data.Code
            };
        }
    }
}
