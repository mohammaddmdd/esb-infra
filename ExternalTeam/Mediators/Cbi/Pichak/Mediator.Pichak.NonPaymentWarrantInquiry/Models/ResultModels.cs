using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Pichak.NonPaymentWarrantInquiry.Models.SubModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Pichak.NonPaymentWarrantInquiry.Models
{
    public interface IResponseBody { }
    public class BaseResult 
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }

    public class SuccessResult : BaseResult, IResponseBody
    {
        public SuccessResultData ResultData { get; set; }

        internal static SuccessResult Create(SuccessResponse responseModel, Message message, string traceId)
        {
            if (message is null )
                return null;

            return new SuccessResult
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = SuccessResultData.Create(responseModel, traceId)
            };
        }
    }

    public class UnSuccessResult : BaseResult, IResponseBody
    {
        public UnSuccessResultData ResultData { get; set; }

        internal static UnSuccessResult CreateFailedResult(FailedValidationResponse failedResponse, Message validationMessage, Message message, string traceId)
        {
            List<ErrorItem> errorList = null;

            if (failedResponse != null && validationMessage != null)
            {
                errorList = failedResponse.ErrorMessage?.Where(e => !e.Key.Trim().Contains(' '))?
                    .Select(e =>
                        new ErrorItem
                        {
                            Desc = validationMessage.FaMessage,
                            Code = validationMessage.RsCode,
                            ParamName = e.Key.Split('.').LastOrDefault(),
                            ParamPath = e.Key
                        }).ToList();
            }

            return new UnSuccessResult
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = UnSuccessResultData.Set(traceId),
                ErrorList = errorList != null && errorList.Any() ? errorList : null
            };
        }

    }
}
