using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.TopUpGeneral.Purchase.Models.SubModels;

namespace Mediator.Ex.TopUpGeneral.Purchase.Models
{
    public class BaseResult
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }

    #region Ebtekar

    public class EbtekarResult : BaseResult
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EbtekarResultData ResultData { get; set; }

        public static EbtekarResult Create(InputRequest inputRequest, EbtekarResponse response)
        {
            if (response is null) return null;

            return new EbtekarResult
            {
                IsSuccess = response.IsSuccess,
                RsCode = response.RsCode,
                Message = response.Message,
                ResultData = EbtekarResultData.Create(inputRequest, response)
            };
        }
    }

    #endregion

    #region Parsian

    public class ParsianResult : BaseResult
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ParsianResultData ResultData { get; set; }

        public static ParsianResult Create(InputRequest inputRequest, ParsianTopupSaleResponse response)
        {
            if (response is null) return null;

            return new ParsianResult
            {
                IsSuccess = response.IsSuccess,
                RsCode = response.RsCode,
                Message = response.Message,
                ResultData = ParsianResultData.Create(inputRequest, response)
            };
        }
    }

    #endregion
}
