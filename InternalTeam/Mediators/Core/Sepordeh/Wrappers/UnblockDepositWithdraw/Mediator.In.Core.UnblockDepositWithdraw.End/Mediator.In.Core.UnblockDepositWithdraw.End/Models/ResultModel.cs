using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;


namespace Mediator.In.Core.UnblockDepositWithdraw.End.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool? IsSuccess { get; set; }
        public string Message { get; set; }
        public int? RsCode { get; set; }
        public string TransactionDate { get; set; }

        public static string SetSuccessModel(UnblockDepositWithoutAmountPhoenixResponseModel newBlockDepositResponseModel, string responseDateTime)
        {
            return new ResultModel
            {
                IsSuccess = newBlockDepositResponseModel?.IsSuccess,
                TransactionDate = newBlockDepositResponseModel?.ResultData?.TransactionDate != null ? newBlockDepositResponseModel?.ResultData?.TransactionDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss") : responseDateTime?.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                RsCode = newBlockDepositResponseModel?.RsCode,
                Message = newBlockDepositResponseModel?.Message,
            }.ToJson();
        }
    }
}
