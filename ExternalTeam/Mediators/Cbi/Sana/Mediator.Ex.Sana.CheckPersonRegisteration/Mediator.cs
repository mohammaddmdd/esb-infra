using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sana.CheckPersonRegisteration.Shared;
using Mediator.Ex.Sana.CheckPersonRegisteration.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sana.CheckPersonRegisteration.Extensions;

//ESBEX-2919
namespace Mediator.Ex.Sana.CheckPersonRegisteration
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                CalculateHeader(dispatcherMessage);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SanaResponseIsEmpty", (int)RsCodeTypes.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SanaResponseIsNull", (int)RsCodeTypes.InvalidServerResponse);
                if (response.ResultValue is null)
                    throw new MediatorException("SanaResponseResultValueIsNull", (int)RsCodeTypes.InvalidServerResponse);

                Message message;
                Result result;
                var resultValue = response.ResultValue.GetValueOrDefault();

                if (resultValue)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                else if (!resultValue && response.ErrorCode is null)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.NoPersonFound);
                else if (!resultValue && response.ErrorCode is not null)
                {
                    if (response.ErrorCode.IsDigit())
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ErrorCode);
                    else
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, RsCodeTypes.InvalidServerResponse.ToSafeString());
                }
                else
                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, RsCodeTypes.InvalidServerResponse.ToSafeString());

                result = Result.Set(response, message);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        #region PrivateMethod

        private static void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions[MediatorConst.Username];
            var password = dispatcherMessage.ApiOptions[MediatorConst.Password];
            var token = dispatcherMessage.ApiOptions[MediatorConst.TokenValue];
            //var cookie = dispatcherMessage.ApiOptions[MediatorConst.Cookie];
            //var auth = $"{username}:{password}:{token}:{cookie}";

            var authorization = $"{MediatorConst.Basic} {Convert.ToBase64String(($"{username}:{password}").ConvertToBytes())}";

            var headers = new Dictionary<string, string>()
                {
                    { MediatorConst.Authorization, authorization },
                    { MediatorConst.TokenKey, token }
                };

            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }

        #endregion
    }
}