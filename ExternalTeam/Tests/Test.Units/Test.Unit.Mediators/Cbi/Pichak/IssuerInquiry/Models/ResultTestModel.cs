using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Models
{
    public interface IResult
    {
        bool IsSuccess { get; set; }
        int RsCode { get; set; }
        string Message { get; set; }
    }

    public class ResultTest : IResult
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataTest ResultData { get; set; }

        //public static IResult CreateSuccess(Message message, ResponseTest pichakResponse, string requestTraceId)
        //{
        //    if (message == null)
        //        return null;
        //    return new ResultTest
        //    {
        //        RsCode = message.RsCode,
        //        IsSuccess = message.RsCode == 1,
        //        Message = message.FaMessage,
        //        ResultData = ResultDataTest.Set(requestTraceId, pichakResponse)
        //    };
        //}

        public static IResult CreateSuccess(ResponseTest pichakResponse, string requestTraceId)
        {
            return new ResultTest
            {
                ResultData = ResultDataTest.Set(requestTraceId, pichakResponse)
            };
        }

        public static IResult CreateFailed(Message message, string requestTraceId)
        {
            if (message == null)
                return null;
            return new ResultTest
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataTest.Set(requestTraceId)
            };
        }

        public static IResult CreateFailed(Message rootMessage, Message errorMessage, FailedValidationResponseTest failedValidationResponse, string requestTraceId)
        {
            if (failedValidationResponse == null)
                return null;
            var errorList = failedValidationResponse.errorMessage?
                     .Where(x => !x.Key.Trim().Contains(' '))
                     ?.Select(x => new ErrorItem
                     {
                         ParamName = x.Key.Split('.').Last(),
                         Code = errorMessage.RsCode,
                         ParamPath = x.Key,
                         Desc = errorMessage.FaMessage
                     })?.ToList();

            return new ResultTest
            {
                IsSuccess = false,
                RsCode = rootMessage.RsCode,
                Message = rootMessage.FaMessage,
                ResultData = ResultDataTest.Set(requestTraceId),
                ErrorList = errorList != null && errorList.Any() ? errorList : null
            };
        }
    }
}
