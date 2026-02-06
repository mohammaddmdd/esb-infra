using Mediator.In.Core.InquiryLightDocument.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Core.InquiryLightDocument.Common
{
    public static class Helpers
    {
        public static void ValidateInput(InputRequestModel inputRequest)
        {
            if (string.IsNullOrEmpty(inputRequest.TransactionId) &&
                string.IsNullOrEmpty(inputRequest.DocumentNumber) &&
                string.IsNullOrEmpty(inputRequest.TransactionCode))
                throw new MediatorException("InputNotValid", 1038,
                    new List<ErrorItem>() {
                        new ErrorItem { Code=3064,ParamName = "TransactionId",ParamPath="TransactionId" },
                        new ErrorItem { Code=3064,ParamName = "DocumentNumber",ParamPath="DocumentNumber" },
                        new ErrorItem { Code=3064,ParamName = "TransactionCode",ParamPath="TransactionCode" }});
        }
    }
}
