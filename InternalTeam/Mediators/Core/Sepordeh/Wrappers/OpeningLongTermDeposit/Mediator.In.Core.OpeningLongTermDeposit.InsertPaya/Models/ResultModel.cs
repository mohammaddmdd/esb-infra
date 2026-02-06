namespace Mediator.In.Core.OpeningLongTermDeposit.InsertPaya.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }

        public static ResultModel Create(OpenIncapableDepositResultModel responseModel, PayaResponseModel payaResponse, string transactionId, long inputAmount)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultModel
            {
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
                ResultData = ResultDataModel.Create(responseModel, payaResponse, transactionId, inputAmount),
            };
        }
    }
}

