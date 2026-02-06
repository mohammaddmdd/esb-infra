using Polly;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.In.Core.SearchCustomerImageInquiryInfoByCustomerNumber.Models;
using Mediator.In.Core.SearchCustomerImageInquiryInfoByCustomerNumber.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;
using System.Collections.Generic;

namespace Mediator.In.Core.SearchCustomerImageInquiryInfoByCustomerNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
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
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;
                await Policy<dynamic>
                .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CustomerImageInquiryInfoVO>());

                Message message;
                if (deserializedResult is CustomerImageInquiryInfoVO responseModel)
                {

                    message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, responseModel.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = Result.Create(message, responseModel);
                    }
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(responseModel?.ErrorMessage) ? message.FaMessage : responseModel?.ErrorMessage;
                        dispatcherMessage.EndPointResponse = Result.Create(message);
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
                throw new MediatorException("OutFlowException",0);
            }
        }
    }
}