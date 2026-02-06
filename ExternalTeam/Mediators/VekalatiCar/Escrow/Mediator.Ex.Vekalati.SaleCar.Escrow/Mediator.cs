using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Vekalati.SaleCar.Escrow.Models;
using Mediator.Ex.Vekalati.SaleCar.Escrow.Helpers;
using Mediator.Ex.Vekalati.SaleCar.Escrow.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Vekalati.SaleCar.Escrow
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = body.JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest);
                var xApiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.XApiKeyValue);
                CalculateHeaders(dispatcherMessage, xApiKey);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;
                if (response.Data.HasValue && response.Data is true)
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult));
                else
                {
                   message= await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Settings?.Data?.Code?.ToSafeString());
                    if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Settings?.Data?.Message))
                        message.FaMessage = response.Settings?.Data?.Message;
                    result = Result.Create(message);
                }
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
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS       

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string apiKey)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.XApiKey, apiKey },
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }
        #endregion
    }
}
