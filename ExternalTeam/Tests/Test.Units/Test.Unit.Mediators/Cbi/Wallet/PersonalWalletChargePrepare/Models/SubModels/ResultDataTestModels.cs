namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepare.Models.SubModels
{
    public class ResultDataTest
    {
        public string RequestNo { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response?.Message?.Data?.ResultSet?.Output == null) return null;

            return new ResultDataTest
            {
                RequestNo = response.Message.Data.ResultSet.Output.RequestNo,
            };
        }
    }
}
