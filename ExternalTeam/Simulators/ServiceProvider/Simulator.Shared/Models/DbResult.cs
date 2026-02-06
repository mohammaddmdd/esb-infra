using Simulator.Shared.Enums;
using Simulator.Shared.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Shared.Models
{
    public class DbResult<T>
    {
        public DbResult() { }
        public DbResult(T data)
        {
            ResultData = data;
        }
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public T ResultData { get; set; }
    }

    public class DbResultSuccess<T> : DbResult<T>
    {
        public DbResultSuccess(T data, string message = "عمليات با موفقيت انجام شد", int rsCode = 1) : base(data)
        {
            Message = message;
            RsCode = rsCode;
            IsSuccess = true;
        }
        public static Task<DbResultSuccess<T>> Create(T data, string message = "عمليات با موفقيت انجام شد", int rsCode = 1)
        {
            return Task.FromResult(new DbResultSuccess<T>(data, message, rsCode));
        }
    }
    public class DbResultFailed<T> : DbResult<T>
    {
        public FailureType FailureType { get; set; }
        public DbResultFailed(string message = "به علت بروز مشکل عملیات شما انجام نشد", int rsCode = 0, FailureType failureType = FailureType.BadRequest) : base()
        {
            Message = message;
            RsCode = rsCode;
            FailureType = failureType;
        }
        public DbResultFailed(T data, string message = "به علت بروز مشکل عملیات شما انجام نشد", int rsCode = 0, FailureType failureType = FailureType.BadRequest) : base(data)
        {
            Message = message;
            RsCode = rsCode;
            FailureType = failureType;
        }

        public static Task<DbResultFailed<T>> Create(string message = "به علت بروز مشکل عملیات شما انجام نشد", int rsCode = 0, T data = default, FailureType failureType = FailureType.BadRequest)
        {
            return Task.FromResult(new DbResultFailed<T>(data, message, rsCode, failureType));
        }
    }
}
