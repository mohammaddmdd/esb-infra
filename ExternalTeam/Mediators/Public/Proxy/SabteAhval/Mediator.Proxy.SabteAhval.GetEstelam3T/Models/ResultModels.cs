using Mediator.Proxy.SabteAhval.GetEstelam3T.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Proxy.SabteAhval.GetEstelam3T.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public EsbResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public object Exceptions { get; set; }

        public static Result Create(Response response)
        {
            if (response is null)
                return null;

            return new Result
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.IsSuccess,                            
                ResultData = EsbResultData.Set(response.ResultData),
                Exceptions = response.ResultData?.Exception
            };
        }
    }
}
