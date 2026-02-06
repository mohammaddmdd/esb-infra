using Mediator.In.Core.CloseCurrentSavingDeposits.Helpers;
using Mediator.In.Core.CloseCurrentSavingDeposits.Models;
using Mediator.In.Core.CloseCurrentSavingDeposits.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.In.Core.CloseCurrentSavingDeposits
{
    public class Mediator: IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
               List<string> depositNumbers = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>().DepositNumbers;
                Validator.InputValidation(depositNumbers);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(
                               depositNumbers,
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
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializeResponse = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());
                if (deserializeResponse is ResponseModel responseModel)
                {
                   var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = await ResultModel.Create(message,requestManager,responseModel);
                }
                else
                {
                    var generalVoModel = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, generalVoModel?.rsCode);
                    if (!string.IsNullOrEmpty(generalVoModel?.errorMessage))
                    {
                        message.FaMessage = generalVoModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = await ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = Consts.ResultContentType;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}