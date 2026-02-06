using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.In.Core.BlockDepositWithdraw.Start.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string BlockOrUnBlockLetterId { get; set; }
        public string TransactionDate { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Iban { get; set; }
        

        public static string CreateUnSuccess(ResultModel resultModel)
        {
            return new ResultModel
            {
                IsSuccess = false,
                Message = resultModel.Message,
                RsCode = resultModel.RsCode,
                BlockOrUnBlockLetterId = "",
                TransactionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm.ss"),
            }.ToJson();
        }
    }
}
