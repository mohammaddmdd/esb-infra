using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using Mediator.OpenDepositWithoutInterest.Models;
using Polly;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.OpenDepositWithoutInterest.Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.OpenDepositWithoutInterest.Helpers;

namespace Mediator.OpenDepositWithoutInterest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var mediatorOptions = dispatcherMessage.ApiOptions;

                    await Validator.CheckTransactionId(dispatcherMessage, requestManager, inputRequest);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = ProviderRequestModel.Create(
                    inputRequest,
                   mediatorOptions[CertConsts.CoreUsername],
                   mediatorOptions[CertConsts.CorePassword],
                   mediatorOptions[CertConsts.CoreCurrentBranch],
                   mediatorOptions[CertConsts.CoreIP]
                );
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = CertConsts.UrlEncodedContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;
                string result;
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1060);
                    result = ResultModel.CreateFailed(message, false);
                }
                else
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                      .Handle<InvalidOperationException>()
                      .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                      .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

                    if (serializedResult is ResponseModel castModel)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages(CertConsts.SourceName, castModel.TransferMoneyReturnVO.RsCode);
                        if (message.RsCode == 1)
                            result = ResultModel.CreateSuccess(castModel.TransferMoneyReturnVO, message);

                        else
                        {
                            bool isSuccess = castModel.TransferMoneyReturnVO.RsCode.ToLower() == "ge_98";
                            message.FaMessage = castModel.TransferMoneyReturnVO.ErrorMessage;
                            result = ResultModel.CreateFailed(message, isSuccess);
                        }
                    }
                    else
                    {
                        var generalModel = (serializedResult as GeneralVO);
                        var message = await requestManager.GetThirdPartyResultMessages(CertConsts.SourceName, generalModel.rsCode);
                        message.FaMessage = generalModel.errorMessage;
                        result = ResultModel.CreateFailed(message, false);
                    }
                }

                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = CertConsts.ContentTypeJson;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

    }
}





