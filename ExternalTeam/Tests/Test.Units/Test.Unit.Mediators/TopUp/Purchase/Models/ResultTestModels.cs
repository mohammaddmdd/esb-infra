using System.Collections.Generic;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Test.Unit.Mediators.TopUp.Purchase.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.Purchase.Models
{
    public class BaseResultTest
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }

    #region Ebtekar

    public class EbtekarResultTest : BaseResultTest
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EbtekarResultDataTest ResultData { get; set; }

        internal static EbtekarResultTest Create(InputRequestTest inputRequest, ResponseTest response)
        {
            if (response is null) return null;

            return new EbtekarResultTest
            {
                IsSuccess = response.IsSuccess,
                RsCode = response.RsCode,
                Message = response.Message,
                ResultData = EbtekarResultDataTest.Create(inputRequest, response)
            };
        }
    }

    #endregion
}
