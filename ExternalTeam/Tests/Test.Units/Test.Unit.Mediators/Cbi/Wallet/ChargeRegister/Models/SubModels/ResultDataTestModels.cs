namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Models.SubModels
{
    public class ResultDataTest
    {
        public int? TryCount { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response?.Message?.Data?.ResultSet?.Output?.TryCount == null) return null;

            return new ResultDataTest
            {
                TryCount = response.Message.Data.ResultSet.Output.TryCount,
            };
        }
    }
}
