using Mediator.Ex.Newspaper.GetIdDescription.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ResultData = Mediator.Ex.Newspaper.GetIdDescription.Models.SubModels.ResultData;

namespace Mediator.Ex.Newspaper.GetIdDescription.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, List<DescriptionResponse> response)
        {
            if (message == null) return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultData.Create(response)
            };
        }

        internal static string Create(List<DescriptionResponse> response)
        {
            throw new NotImplementedException();
        }
    }
}
