using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.OpenIncapableDeposit.Models
{
    public class ResultDataModel
    {
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string CurrentAmount { get; set; }
        public string CurrentWithdrawableAmount { get; set; }
        public string TransactionId { get; set; }


        public static ResultDataModel Create(ResponseModel responseModel, string transactionId)
        {
            if (responseModel == null || responseModel.TransferMoneyReturnVO == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                DepositNumber = responseModel.TransferMoneyReturnVO.DepositNumber,
                Iban = responseModel.TransferMoneyReturnVO.DepositIBAN,
                CurrentAmount = null,
                CurrentWithdrawableAmount = null,
                TransactionId = transactionId
            };
        }
    }
}
