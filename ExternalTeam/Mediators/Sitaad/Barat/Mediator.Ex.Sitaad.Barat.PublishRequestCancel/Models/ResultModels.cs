using ResultData = Mediator.Ex.Sitaad.Barat.PublishRequestCancel.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.Barat.PublishRequestCancel.Models.SubModels;
using Mediator.Ex.Sitaad.Barat.PublishRequestCancel.Shared;
using Mediator.Ex.Sitaad.Barat.PublishRequestCancel.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Linq;
using System.Text;
using System;

namespace Mediator.Ex.Sitaad.Barat.PublishRequestCancel.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, Data response = null)
        {
            if (message is null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
