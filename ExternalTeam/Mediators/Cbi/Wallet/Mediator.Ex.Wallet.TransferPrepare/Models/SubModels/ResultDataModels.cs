
namespace Mediator.Ex.Wallet.TransferPrepare.Models.SubModels
{
    public class ResultData
    {
        public string RequestNo { get; set; }

        public static ResultData Create(MessageResponse response)
        {
            if (response?.Data?.ResultSet?.Output is null)
                return null;

            return new ResultData
            {
                RequestNo = response.Data.ResultSet.Output.RequestNo
            };
        }
    }
}
