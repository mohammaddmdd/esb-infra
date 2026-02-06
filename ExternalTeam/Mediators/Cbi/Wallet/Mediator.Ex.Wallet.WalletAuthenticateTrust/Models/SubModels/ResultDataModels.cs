
namespace Mediator.Ex.Wallet.WalletAuthenticateTrust.Models.SubModels
{
    public class ResultData
    {
        public string Authorization { get; set; }

        public static ResultData Set(string response)
        {
            if (string.IsNullOrEmpty(response)) return null;

            return new ResultData
            {
                Authorization = response,
            };
        }
    }
}
