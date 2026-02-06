using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.ExceptionHandler.V18.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.ExceptionHandler.V18.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public long RsCode { get; set; }

        public static Result Create(Message resultMessage) => new()
        {
            IsSuccess = false,
            RsCode = resultMessage.RsCode,
            Message = resultMessage.FaMessage,
        };
    }

    public class SamatEstelamChequeResult : Result
    {
        public EstelamChequeEndPointResult EndPointResponse { get; set; }

        public string ResultData { get; set; }

        public static SamatEstelamChequeResult Create(Message resultMessage, ErrorItem errorItem)
        {
            return new SamatEstelamChequeResult
            {
                IsSuccess = false,
                RsCode = resultMessage.RsCode,
                Message= resultMessage.FaMessage,
                ResultData = null,
                EndPointResponse = EstelamChequeEndPointResult.Create(errorItem.Desc, errorItem.Code)
            };
        }
    }

    public class SamatEstelamChequeDetailsResult : Result
    {
        public EstelamChequeDetailsEndPointResult EndPointResponse { get; set; }

        public ReturnValue ResultData { get; set; }

        public static SamatEstelamChequeDetailsResult Create(Message resultMessage, ErrorItem errorItem)
        {
            return new SamatEstelamChequeDetailsResult
            {
                IsSuccess = false,
                RsCode = resultMessage.RsCode,
                Message= resultMessage.FaMessage,
                ResultData = null,
                EndPointResponse = EstelamChequeDetailsEndPointResult.Create(errorItem.Desc, errorItem.Code)
            };
        }
        public static SamatEstelamChequeDetailsResult CreateWithNull(Message resultMessage, ErrorItem errorItem)
        {
            return new SamatEstelamChequeDetailsResult
            {
                IsSuccess = false,
                RsCode = resultMessage.RsCode,
                Message= resultMessage.FaMessage,
                ResultData = ReturnValue.Create(),
                EndPointResponse = EstelamChequeDetailsEndPointResult.Create()
            };
        }
    }
}
