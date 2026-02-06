using Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, Response response)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Set(response)
            };
        }
    }

    public class ResultData
    {
        public List<LoanContractSrv> LoanContractListByInvoice { get; set; }

        public string ReferenceNumber { get; set; }

        public int Count { get; set; }

        public string Ott { get; set; }

        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                LoanContractListByInvoice = response.Result?.Select(LoanContractSrv.Set).ToList(),
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber
            };
        }
    }
}
