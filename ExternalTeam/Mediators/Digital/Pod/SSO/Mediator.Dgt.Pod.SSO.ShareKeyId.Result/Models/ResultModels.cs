using Mediator.Ex.Dgt.Pod.SSO.ShareKeyId.Result.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Dgt.Pod.SSO.ShareKeyId.Result.Models
{
    public class ShareKeyIdResult
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ShareKeyIdResultData ResultData { get; set; }
    }
}
