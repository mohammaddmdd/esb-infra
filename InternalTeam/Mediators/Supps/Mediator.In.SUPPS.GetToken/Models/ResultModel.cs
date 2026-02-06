using System.Net;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.In.SUPPS.GetToken.Helper;
using Mediator.In.SUPPS.GetToken.Models;

namespace Mediator.In.SUPPS.GetToken
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string Token { get; set; }

        public async static Task<string> SetSuccessResult(string token, IRequestManager requestManager)
        {
            Message message = await requestManager.GetResultMessageByRsCode(CommonHelper.generalErrorRsCode);
            return new ResultModel
            {
                IsSuccess = true,
                RsCode = CommonHelper.generalSuccessRsCode,
                Message = message.FaMessage,
                Token = token
            }.ToJson();
        }

        public static async Task<string> SetErrorResultAsync(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger)
        {
            string errorMessage;
            Message message;
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                message = await requestManager.GetThirdPartyResultMessages(CommonHelper.thirdPartyName, response.code);
                dispatcherMessage.FlowState = false;

                switch (dispatcherMessage.StatusCode)
                {
                    case HttpStatusCode.InternalServerError:
                        errorMessage = response.message;
                        break;
                    case HttpStatusCode.RequestTimeout:
                        {
                            message = await requestManager.GetResultMessageByRsCode(CommonHelper.timeoutRsCode);
                            errorMessage = message.FaMessage;
                            break;
                        }
                    default:
                        logger.LogError($"GetToken Error: {0}", message.EnMessage);
                        message = await requestManager.GetResultMessageByRsCode(CommonHelper.generalErrorRsCode);
                        errorMessage = message.FaMessage;
                        break;

                }
            }
            catch (Exception ex)
            {
                logger.LogError($"GetToken SetErrorResultAsync Exception: {0}", ex.Message);
                throw;
            }

            return new ResultModel
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = errorMessage
            }.ToJson();
        }
    }
}
