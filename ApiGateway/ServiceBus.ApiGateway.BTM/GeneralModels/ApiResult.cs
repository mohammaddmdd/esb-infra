using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ServiceBus.ApiGateway.BTM.GeneralModels
{
    public class ApiResult<T>
    {
        public ApiResult() { }
        public ApiResult(T data)
        {
            ResultData = data;
        }
        [JsonProperty("RsCode")]
        public int RsCode { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("ResultData")]
        public T ResultData { get; set; }
    }

    public class ApiResultSuccess<T> : ApiResult<T>
    {
        public ApiResultSuccess(T data, string message = "عمليات با موفقيت انجام شد", int rsCode = 1) : base(data)
        {
            this.Message = message;
            this.RsCode = rsCode;
            this.IsSuccess = true;
        }
        public static Task<ApiResultSuccess<T>> Create(T data, string message = "عمليات با موفقيت انجام شد", int rsCode = 1)
        {
            return Task.FromResult(new ApiResultSuccess<T>(data, message, rsCode));
        }
    }
    public class ApiResultFailed<T> : ApiResult<T> 
    {
        public ApiResultFailed(string message = "خطا در پردازش تراکنش در سيستم بانکي!", int rsCode = 0) : base()
        {
            this.Message = message;
            this.RsCode = rsCode;
        }
        public ApiResultFailed(T data, string message = "خطا در پردازش تراکنش در سيستم بانکي!", int rsCode = 0) : base(data)
        {
            this.Message = message;
            this.RsCode = rsCode;
        }
        //public static Task<ApiResultFailed<T>> Create(string message= "خطا در پردازش تراکنش در سيستم بانکي!", int rsCode=0)
        //{
        //    return Task.FromResult(new ApiResultFailed<T>(message, rsCode));
        //} 

        public static Task<ApiResultFailed<T>> Create(string message = "خطا در پردازش تراکنش در سيستم بانکي!", int rsCode = 0, T data = default)
        {
            return Task.FromResult(new ApiResultFailed<T>(data, message, rsCode));
        }
    }
}
