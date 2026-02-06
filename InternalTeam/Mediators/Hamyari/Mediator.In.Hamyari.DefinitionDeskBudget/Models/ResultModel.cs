using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Hamyari.DefinitionDeskBudget.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, SuccessfulResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }
    public class Result
    {
        public string DeskBudgetId { get; set; }

        public string RowVersion { get; set; }
     
        public static Result Set(SuccessfulResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new Result
            {
                DeskBudgetId = responseModel.Id.ToString(),
                RowVersion = responseModel.RowVersion.ToString()
            };
        }
    }
}
