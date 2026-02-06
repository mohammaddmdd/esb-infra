using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Core.GuaranteeFileListByCustomerNumber.End.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Set(ResultModel model)
        {
            return new ResultModel
            {
                IsSuccess = model.RsCode == 1,
                Message = model.Message,
                RsCode = model.RsCode,
            }.ToJson();
        }
    }
}


