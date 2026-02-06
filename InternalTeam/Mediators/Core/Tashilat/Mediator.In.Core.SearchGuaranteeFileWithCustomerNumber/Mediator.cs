using Mediator.In.Core.SearchGuaranteeFileWithCustomerNumber.Models;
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
using System.Threading.Tasks;

namespace Mediator.In.Core.SearchGuaranteeFileWithCustomerNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                var username = dispatcherMessage.ApiOptions[Consts.Username];
                var password = dispatcherMessage.ApiOptions[Consts.Password];
                var ip = dispatcherMessage.ApiOptions[Consts.Ip];
                var currentBranch = dispatcherMessage.ApiOptions[Consts.CurrentBranch];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(requestModel, username, password, ip, currentBranch, Consts.ServiceName);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = Consts.InputContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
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
                    .FallbackAsync(async secondCancellationToken => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                if (deserializeResponse is ResponseModel responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, responseModel.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(responseModel.ErrorMessage))
                        {
                            message.FaMessage = responseModel.ErrorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var generalResponseModel = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, generalResponseModel?.rsCode);
                    if (!string.IsNullOrEmpty(generalResponseModel?.errorMessage))
                    {
                        message.FaMessage = generalResponseModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = Consts.OutputContentType;
        }
    }
}
