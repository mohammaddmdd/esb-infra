
namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Models.SubModels
{
    public class ResultDataTest
    {
        public string WalletNo { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null) return null;

            return new ResultDataTest
            {
                WalletNo = response.Message.Data.ResultSet.Output.WalletInfo.WalletNo,
            };
        }
    }
}
