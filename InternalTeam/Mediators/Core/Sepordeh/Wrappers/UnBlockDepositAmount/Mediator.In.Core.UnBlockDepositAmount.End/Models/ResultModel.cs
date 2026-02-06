using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.In.Core.UnBlockDepositAmount.End.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool? IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string TransactionDate { get; set; }

        public static string SetSuccessModel(UnBlockDepositAmountPhoenixResponseModel responseModel)
        {
            return new ResultModel
            {
                IsSuccess = responseModel?.IsSuccess,
                TransactionDate = responseModel.IsSuccess ? responseModel.ResultData.TransactionDate : DateTime.Now.ToString().ToPersianDateWithFormat("yyyy/MM/dd-HH:mm.ss.fff"),
                RsCode = responseModel.RsCode,
                Message = responseModel.Message,
            }.ToJson();
        }
    }
}
