namespace Mediator.Ex.Wallet.ChargeComplete.Models.SubModels
{
    public class ResultData
    {
        public object OutParam { get; set; }

        public EsbResultSet ResultSet { get; set; }

        public static ResultData Create(Response response)
        {
            if (response is null || response?.Message?.Data is null) return null;

            return new ResultData
            {
                OutParam = response.Message.Data.OutParam,
                ResultSet = EsbResultSet.Set(response) ,               
            };
        }
    }
}
