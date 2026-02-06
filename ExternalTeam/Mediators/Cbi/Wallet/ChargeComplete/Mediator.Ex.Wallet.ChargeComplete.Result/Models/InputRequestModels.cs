using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Wallet.ChargeComplete.Result.Models
{
    public class InputRequest
    {
        public string HostKey { get; set; }
        public string NationalCode { get; set; }
        public string RequestNo { get; set; }
    }

    public class CoreInputRequest
    {
        public SubModels.ResultData ResultData { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }
}
