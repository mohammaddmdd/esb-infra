using Mediator.Samat.GetTraceCD.Models.SubModels;
using Mediator.Samat.GetTraceCD.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Samat.GetTraceCD.Models
{
    public interface IResult { }
    public class Result
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string ResultData { get; set; }
    }
    public class ResultV3 : Result
    {
        public GetTashilatTraceCDResult EndPointResponse { get; set; }

        public static ResultV3 Create(GetTashilatTraceCDResult response, Message message)
        {
            if (message == null || response == null) 
                return null;

            return new ResultV3
            {
                EndPointResponse = response,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = response.ReturnValue,
            };
        }
    }

    public class ResultV2 : Result
    {
        public GetTraceCDResult EndPointResponse { get; set; }
        public static ResultV2 Create(GetTraceCDResult response, Message message)
        {
            if (message == null || response == null) 
                return null;

            return new ResultV2
            {
                EndPointResponse = response,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = response.ReturnValue,
            };
        }
    }
}
