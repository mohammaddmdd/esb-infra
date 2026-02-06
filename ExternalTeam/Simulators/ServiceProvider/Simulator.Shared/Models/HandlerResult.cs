using Simulator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Shared.Models
{
    public class HandlerResult<T>
    {
        public HandlerResult() { }
        public HandlerResult(T data)
        {
            ResultData = data;
        }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public T ResultData { get; set; }
    }

    public class HandlerResultSuccess<T> : HandlerResult<T>
    {
        public HandlerResultSuccess(T data, string message = "عمليات با موفقيت انجام شد", int rsCode = 1) : base(data)
        {
            Message = message;
            IsSuccess = true;
        }
        public static Task<HandlerResultSuccess<T>> Create(T data, string message = "عمليات با موفقيت انجام شد", int rsCode = 1)
        {
            return Task.FromResult(new HandlerResultSuccess<T>(data, message, rsCode));
        }
    }
    public class HandlerResultFailed<T> : HandlerResult<T>
    {
        public FailureType FailureType { get; set; }
        public HandlerResultFailed(string message = "به علت بروز مشکل عملیات شما انجام نشد", int rsCode = 0, FailureType failureType = FailureType.BadRequest) : base()
        {
            Message = message;
            FailureType = failureType;
        }
        public HandlerResultFailed(T data, string message = "به علت بروز مشکل عملیات شما انجام نشد", int rsCode = 0, FailureType failureType = FailureType.BadRequest) : base(data)
        {
            Message = message;
            FailureType = failureType;
        }

        public static Task<HandlerResultFailed<T>> Create(string message = "به علت بروز مشکل عملیات شما انجام نشد", int rsCode = 0, T data = default, FailureType failureType = FailureType.BadRequest)
        {
            return Task.FromResult(new HandlerResultFailed<T>(data, message, rsCode, failureType));
        }
    }
}
