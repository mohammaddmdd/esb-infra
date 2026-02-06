using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.InquiryTransfer.Models
{
    public class GeneralResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }

    public class SuccessResult : GeneralResult
    {
        public SuccessResultData ResultData { get; set; }

        internal static SuccessResult CreateResultData(SuccessResponse responseModel, Message message, string traceId)
        {
            if (message == null || !responseModel.Holders.Any())
                return null;
            return new SuccessResult
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = SuccessResultData.Set(responseModel, traceId)
            };
        }
    }

    public class UnSuccessResult : GeneralResult
    {
        public UnSuccessResultData ResultData { get; set; }

        internal static UnSuccessResult CreateFailedResponse(FailedValidationResponse failedResponse, Message validationMessage, Message message, string traceId)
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
