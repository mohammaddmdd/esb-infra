using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.ModernBanking.GetAccessToken.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public static string Set(Message message, SuccessResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(responseModel)
            }.ToJson();
        }
    }
    public class ResultData
    {
        public string AccessToken { get; set; }
        public int ExpiresIn { get; set; }
        public string TokenType { get; set; }
        public string RefreshToken { get; set; }
        public string Scope { get; set; }
        public static ResultData Set(SuccessResponseModel responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                AccessToken = responseModel.Access_token,
                ExpiresIn = responseModel.Expires_in,
                TokenType = responseModel.Token_type,
                RefreshToken = responseModel.Refresh_token,
                Scope = responseModel.Scope
            };
        }
    }
}