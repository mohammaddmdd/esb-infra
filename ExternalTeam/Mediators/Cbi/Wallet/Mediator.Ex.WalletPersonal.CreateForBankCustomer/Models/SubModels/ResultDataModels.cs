
namespace Mediator.Ex.WalletPersonal.CreateForBankCustomer.Models.SubModels
{
    public class ResultData
    {
        public string WalletNo { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.Message?.Data?.ResultSet?.Output?.WalletInfo == null) return null;

            return new ResultData
            {
                WalletNo = response.Message.Data.ResultSet.Output.WalletInfo.WalletNo,
            };
        }
    }
}
