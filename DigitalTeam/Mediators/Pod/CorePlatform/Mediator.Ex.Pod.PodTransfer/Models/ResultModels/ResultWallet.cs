using Mediator.Ex.Pod.PodTransfer.Models.ResponseModels;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResultModels
{
    public class ResultWallet
    {
        public string Code { get; set; }

        public string Name { get; set; }

        internal static ResultWallet Create(ReponseWalletsrv data)
        {
            if (data == null) return null;

            return new ResultWallet()
            {
                Code = data.Code,
                Name = data.Name
            };
        }
    }
}
