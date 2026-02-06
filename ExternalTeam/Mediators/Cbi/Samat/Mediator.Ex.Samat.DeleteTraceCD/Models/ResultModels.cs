using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Samat.DeleteTraceCD.Models
{
    public interface IResult { }

    public class Result : IResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Set(Message message, List<ErrorItem> errors = null)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors
            };
        }
    }

    public class EsbPureResult : IResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
        public List<SamatError> ProviderErrorList { get; set; }

        public static EsbPureResult Set(DeleteTraceCDResult deleteTraceCDResult, Message message, List<ErrorItem> errors = null)
        {
            if (message == null)
                return null;

            return new EsbPureResult()
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ProviderErrorList = deleteTraceCDResult?.Errors?.Error != null && deleteTraceCDResult.Errors.Error.Count != 0 ? SamatError.Set(deleteTraceCDResult.Errors.Error) : null
            };
        }
    }

    public class SamatError
    {
        public string ErrorCd { get; set; }

        public string ErrorDsc { get; set; }

        public static SamatError Set(Error error)
        {
            return new SamatError
            {
                ErrorCd = error.ErrorCd,
                ErrorDsc = error.ErrorDsc
            };
        }
        public static List<SamatError> Set(List<Error> errors)
        {
            if (errors == null) return null;
            return [.. errors.Select(p => new SamatError { ErrorCd = p.ErrorCd?.Trim(), ErrorDsc = p.ErrorDsc?.Trim() })];
        }
    }
}
