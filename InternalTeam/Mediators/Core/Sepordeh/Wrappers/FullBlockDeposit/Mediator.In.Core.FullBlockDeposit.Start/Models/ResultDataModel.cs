using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.FullBlockDeposit.Start.Models
{
    public class ResultDataModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BlockOrUnBlockLetterId { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || !response.IsSuccess)
            {
                return null;
            }

            return new ResultDataModel
            {
                BlockOrUnBlockLetterId = response.ResultData?.Result?.LetterInfo?.LetterIdentifier.ToSafeString(),
            };
        }
    }
}




