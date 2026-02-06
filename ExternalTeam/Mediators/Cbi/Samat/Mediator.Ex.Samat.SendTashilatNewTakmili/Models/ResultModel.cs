using Mediator.Ex.Samat.SendTashilatNewTakmili.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Samat.SendTashilatNewTakmili.Models
{
    public interface IResult { }

    #region ExSamatResult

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
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors
            };
        }
    }
    public class PureResult : IResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
        public List<InnerError> ProviderErrorList { get; set; }
        public static PureResult Set(SendTashilatNewTakmiliResult tashilat, Message message, List<ErrorItem> errors = null)
        {
            if (message == null)
                return null;

            return new PureResult()
            {
                ProviderErrorList = tashilat?.Errors?.Error != null && tashilat.Errors.Error.Count != 0 ? InnerError.Set(tashilat.Errors.Error) : null,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors
            };
        }
    }

    #endregion

    #region SamatResult

    public class SamatResult : IResult
    {
        public SamatError Errors { get; set; }

        public string HasError { get; set; }

        public string ReturnValue { get; set; }

        public static SamatResult Set(SendTashilatNewTakmiliResult tashilat)
        {
            return new SamatResult
            {
                Errors = tashilat?.Errors != null && tashilat.Errors.Error.Any() ? SamatError.Set(tashilat.Errors.Error.FirstOrDefault()) : null,
                HasError = tashilat?.HasError != null ? tashilat?.HasError.ToSafeString() : null,
                ReturnValue = tashilat?.ReturnValue != null ? tashilat.ReturnValue.ToSafeString() : null
            };
        }
    }

    public class SamatError
    {
        public InnerError Error { get; set; }

        public static SamatError Set(Error error)
        {
            if (error is null)
                return null;

            return new SamatError
            {
                Error = InnerError.Set(error)
            };
        }
    }


    public class InnerError
    {
        public string ErrorCd { get; set; }

        public string ErrorDsc { get; set; }

        public static InnerError Set(Error error)
        {
            return new InnerError
            {
                ErrorCd = error.ErrorCd,
                ErrorDsc = error.ErrorDsc
            };
        }
        public static List<InnerError> Set(List<Error> errors)
        {
            if (errors == null) return null;
            return [.. errors.Select(p => new InnerError { ErrorCd = p.ErrorCd, ErrorDsc = p.ErrorDsc })];
        }
    }

    #endregion
}
