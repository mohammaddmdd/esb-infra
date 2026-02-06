using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.OpeningLongTermDeposit.InsertPaya.Models
{
    public class ResultDataModel
    {
        public string DepositNumber { get; set; }
        public string CurrentAmount { get; set; }
        public string CurrentWithdrawableAmount { get; set; }
        public string Iban { get; set; }
        public string TransactionId { get; set; }


        public static ResultDataModel Create(OpenIncapableDepositResultModel responseModel, PayaResponseModel payaResponse, string transactionId, long inputAmount)
        {
            if (responseModel == null || payaResponse == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                DepositNumber = responseModel.ResultData.DepositNumber.ToSafeString(),
                CurrentAmount = (responseModel.ResultData.CurrentAmount == "0" ||  string.IsNullOrEmpty(responseModel.ResultData.CurrentAmount)) ? inputAmount.ToString() : responseModel.ResultData.CurrentAmount,
                CurrentWithdrawableAmount =( string.IsNullOrEmpty(responseModel.ResultData.CurrentWithdrawableAmount )|| responseModel.ResultData.CurrentWithdrawableAmount == "0") ? inputAmount.ToString() : responseModel.ResultData.CurrentWithdrawableAmount,
                Iban = responseModel.ResultData.Iban,
                TransactionId = transactionId,
            };
        }
    }
}




