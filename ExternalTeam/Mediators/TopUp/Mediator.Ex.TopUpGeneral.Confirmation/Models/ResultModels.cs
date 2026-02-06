using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.TopUpGeneral.Confirmation.Models.SubModels;

namespace Mediator.Ex.TopUpGeneral.Confirmation.Models
{
    public class BaseResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }

    public class EbtekarResult : BaseResult
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EbtekarResultData ResultData { get; set; }

        internal static EbtekarResult Create(Response response)
        {
            if (response is null) return null;

            return new EbtekarResult
            {
                IsSuccess = response.IsSuccess,
                RsCode = response.RsCode,
                Message = response.Message,
                ResultData = EbtekarResultData.Create(response)
            };
        }
    }
}
