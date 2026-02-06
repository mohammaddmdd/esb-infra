namespace Mediator.Ex.Wallet.ChargeRegister.Models.SubModels
{
    public class ResultData
    {
        public int? TryCount { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.Message?.Data?.ResultSet?.Output?.TryCount == null) return null;

            return new ResultData
            {
                TryCount = response.Message.Data.ResultSet.Output.TryCount,
            };
        }
    }
}
