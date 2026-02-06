using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.SabteAhval.GetPersonImageWithoutNationalCard.Shared;
using ResultData = Mediator.SabteAhval.GetPersonImageWithoutNationalCard.Models.SubModels.ResultData;

namespace Mediator.SabteAhval.GetPersonImageWithoutNationalCard.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }        

        public static Result Create(Message message,string image = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Set(image)
            };
        }
    }
}
