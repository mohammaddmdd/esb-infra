namespace Mediator.Ex.Wallet.ChargeComplete.Models.SubModels
{
    public class EsbResultSet
    {        
        public ResultOutput Output { get; set; }

        public static EsbResultSet Set(Response response)
        { 
            if(response is null || response.Message?.Data?.ResultSet?.Output is null) return null;

            return new EsbResultSet
            {
                Output = ResultOutput.Set(response),
            };
        }
    }
}
