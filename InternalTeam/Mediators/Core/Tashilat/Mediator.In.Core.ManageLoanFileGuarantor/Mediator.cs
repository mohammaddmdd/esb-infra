using Mediator.In.Core.ManageLoanFileGuarantor.Models;
using Mediator.In.Core.ManageLoanFileGuarantor.Shared;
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
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.ManageLoanFileGuarantor
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var username = dispatcherMessage.ApiOptions[Consts.CoreUsername];
                var password = dispatcherMessage.ApiOptions[Consts.CorePassword];
                var ip = dispatcherMessage.ApiOptions[Consts.CoreIP];
                var currentBranch = dispatcherMessage.ApiOptions[Consts.CoreCurrentBranch];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(requestModel, username, password, ip, currentBranch);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = Consts.UrlEncodedContentType;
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
                var endPointResponse = dispatcherMessage.EndPointResponse;
                dynamic serializedResult = null;

                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ManageLoanFileGuarantorInfoVO>());

                var resultResponse = string.Empty;
                Message message;

                if (serializedResult is ManageLoanFileGuarantorInfoVO responseModel)
                {
                    var guarantorsInfovoList = responseModel?.GuarantorsInfoVOList;
                    var loanFileGuarantorInfoVO = guarantorsInfovoList?.LoanFileGuarantorInfoVO;
                    message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, responseModel?.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, loanFileGuarantorInfoVO, responseModel.FileNumber);
                    }
                    else
                    { 
                        message.FaMessage = string.IsNullOrEmpty(responseModel?.ErrorMessage) ? message.FaMessage : responseModel?.ErrorMessage;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var model = serializedResult as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, model?.rsCode);
                    message.FaMessage = string.IsNullOrEmpty(model?.errorMessage) ? message.FaMessage : model?.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = Consts.ContentTypeJson;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}