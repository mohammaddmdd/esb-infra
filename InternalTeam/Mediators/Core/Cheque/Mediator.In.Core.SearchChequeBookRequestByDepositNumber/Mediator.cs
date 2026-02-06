using Mediator.In.Core.SearchChequeBookRequestByDepositNumber.Models;
using Mediator.In.Core.SearchChequeBookRequestByDepositNumber.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.SearchChequeBookRequestByDepositNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(
                inputRequest,
                dispatcherMessage.ApiOptions[Consts.CoreUsername],
                dispatcherMessage.ApiOptions[Consts.CorePassword],
                dispatcherMessage.ApiOptions[Consts.CoreIP],
                dispatcherMessage.ApiOptions[Consts.CoreCurrentBranch]
                );

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = Consts.UrlEncodedContentType;
            }
            catch (MediatorException exception)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", (int)RsCodeType.UnknownError);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;
                await Policy<dynamic>
                .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>());

                Message message;
                if (deserializedResult is Response responseModel)
                {
                    var apiChequeBookRequestVO = responseModel?.ApiChequeBookRequestVO;
                    if (apiChequeBookRequestVO == null || !apiChequeBookRequestVO.Any())
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                        dispatcherMessage.EndPointResponse = Result.Create(message);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, apiChequeBookRequestVO?.FirstOrDefault()?.rsCode);
                        if (message.RsCode == (int)RsCodeType.SuccessResult)
                        {
                            dispatcherMessage.EndPointResponse = Result.Create(message, apiChequeBookRequestVO);
                        }
                        else
                        {
                            message.FaMessage = string.IsNullOrEmpty(apiChequeBookRequestVO?.FirstOrDefault()?.errorMessage) ? message.FaMessage : apiChequeBookRequestVO?.FirstOrDefault()?.errorMessage;
                            dispatcherMessage.EndPointResponse = Result.Create(message);
                        }
                    }
                }
                else
                {
                    var model = deserializedResult as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, model.rsCode);
                    message.FaMessage = string.IsNullOrEmpty(model.errorMessage) ? message.FaMessage : model.errorMessage;

                    dispatcherMessage.EndPointResponse = Result.Create(message);
                }
                dispatcherMessage.ContentType = Consts.ContentTypeJson;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", (int)RsCodeType.UnknownError);
            }
        }
    }
}