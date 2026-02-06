using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResultModels
{
    public class WalletSrvResult
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public static WalletSrvResult Set(WalletSrv response)
        {
            if (response == null)
                return null;

            return new WalletSrvResult
            {
                Name = response.Name,
                Code = response.Code
            };
        }
    }
}
