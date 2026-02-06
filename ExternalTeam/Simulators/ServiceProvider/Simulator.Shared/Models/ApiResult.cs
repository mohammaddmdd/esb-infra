using Simulator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Shared.Models
{
    public class ApiResult<T>
    {
        public ApiResult() { }
        public ApiResult(T data)
        {
            ResultData = data;
        }
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public T ResultData { get; set; }
    }

    public class ApiResultSuccess<T> : ApiResult<T>
    {
        public ApiResultSuccess(T data, string message = "عمليات با موفقيت انجام شد", int rsCode = 1) : base(data)
        {
            Message = message;
            RsCode = rsCode;
            IsSuccess = true;
        }
        public static Task<ApiResultSuccess<T>> Create(T data, string message = "عمليات با موفقيت انجام شد", int rsCode = 1)
        {
            return Task.FromResult(new ApiResultSuccess<T>(data, message, rsCode));
        }
    }
    public class ApiResultFailed<T> : ApiResult<T>
    {
        public FailureType FailureType { get; set; }
        public ApiResultFailed(string message = "به علت بروز مشکل عملیات شما انجام نشد", int rsCode = 0, FailureType failureType = FailureType.BadRequest) : base()
        {
            Message = message;
            RsCode = rsCode;
            FailureType = failureType;
        }
        public ApiResultFailed(T data, string message = "به علت بروز مشکل عملیات شما انجام نشد", int rsCode = 0, FailureType failureType = FailureType.BadRequest) : base(data)
        {
            Message = message;
            RsCode = rsCode;
            FailureType = failureType;
        }

        public static Task<ApiResultFailed<T>> Create(string message = "به علت بروز مشکل عملیات شما انجام نشد", int rsCode = 0, T data = default, FailureType failureType = FailureType.BadRequest)
        {
            return Task.FromResult(new ApiResultFailed<T>(data, message, rsCode, failureType));
        }
    }
}
