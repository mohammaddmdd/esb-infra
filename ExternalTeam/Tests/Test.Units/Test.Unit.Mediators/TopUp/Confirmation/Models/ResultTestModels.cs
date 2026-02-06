using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.TopUp.Confirmation.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.Confirmation.Models
{
    public class BaseResultTest
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }

    public class EbtekarResultTest : BaseResultTest
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EbtekarResultDataTest ResultData { get; set; }

        internal static EbtekarResultTest Create(ResponseTest response)
        {
            if (response is null) return null;

            return new EbtekarResultTest
            {
                IsSuccess = response.IsSuccess,
                RsCode = response.RsCode,
                Message = response.Message,
                ResultData = EbtekarResultDataTest.Create(response)
            };
        }
    }
}
