using Mediator.In.Core.GetLoanListForRefah.Models;
using Mediator.In.Core.GetLoanListForRefah.Helpers;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;


namespace Mediator.In.Core.GetLoanListForRefah
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.RequestValidate(inputRequestModel);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequestModel);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                dynamic deserializeResponse = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                if (deserializeResponse is ResponseModel responseModel)
                {
                    if (responseModel?.SearchLoanFileVO == null || !responseModel.SearchLoanFileVO.Any())
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, inputRequestModel);
                    }
                    else
                    {
                        var firstRecord = responseModel.SearchLoanFileVO?.FirstOrDefault();
                        var message = await requestManager.GetThirdPartyResultMessages("Core", firstRecord?.rsCode);
                        if (message.RsCode == 1)
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, inputRequestModel, responseModel.SearchLoanFileVO);
                        else
                        {
                            if (!string.IsNullOrEmpty(firstRecord?.errorMessage))
                                message.FaMessage = firstRecord?.errorMessage;
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, inputRequestModel);
                        }
                    }
                }
                else
                {
                    var generalModel = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel?.rsCode);
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                        message.FaMessage = generalModel.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, inputRequestModel);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}