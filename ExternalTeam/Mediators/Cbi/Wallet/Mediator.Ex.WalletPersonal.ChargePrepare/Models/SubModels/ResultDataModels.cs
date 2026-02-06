namespace Mediator.Ex.WalletPersonal.ChargePrepare.Models.SubModels
{
    public class ResultData
    {
        public string RequestNo { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.Message?.Data?.ResultSet?.Output == null) return null;

            return new ResultData
            {
                RequestNo = response.Message.Data.ResultSet.Output.RequestNo,
            };
        }
    }
}
