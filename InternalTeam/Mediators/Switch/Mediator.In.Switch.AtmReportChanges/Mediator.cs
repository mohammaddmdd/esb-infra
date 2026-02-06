using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;
using Mediator.In.Switch.AtmReportChanges.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Text;
using Mediator.In.Switch.AtmReportChanges.Shared;
using System.Collections.Generic;

namespace Mediator.In.Switch.AtmReportChanges
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var switchToken = dispatcherMessage.GetExtraValue<string>(Consts.SwitchToken);
                var xsrfToken = dispatcherMessage.GetExtraValue<string>(Consts.XSRFTOKEN);
                var refreshToken = dispatcherMessage.GetExtraValue<string>(Consts.RefreshToken);
                var switchOrigin = dispatcherMessage.ApiOptions[Consts.SwitchOrigin];

                if (string.IsNullOrWhiteSpace(switchToken) || string.IsNullOrWhiteSpace(xsrfToken) || string.IsNullOrWhiteSpace(refreshToken))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals(Consts.SwitchLogin, StringComparison.OrdinalIgnoreCase));
                    return;
                }

                OutputRequest.AddHeader(dispatcherMessage, switchToken, xsrfToken, refreshToken, switchOrigin);
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = Consts.ContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException");
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic dynamicResponseModel = null;
                Message message;
                await Policy<dynamic>
                    .Handle<MediatorException>()
                    .FallbackAsync(async cancellationToken => dynamicResponseModel = dispatcherMessage.EndPointResponse?.JsonDeserialize<FailedResponseModel>())
                    .ExecuteAsync(async () => dynamicResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel[]>());

                if (dynamicResponseModel is ResponseModel[] responseModel)
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = Result.Create(message, responseModel);
                }
                else
                {
                    FailedResponseModel failedResponseModel = dynamicResponseModel as FailedResponseModel;
                    var tokenExceptionResponseCodes = dispatcherMessage.ApiOptions["In-Srm-tokenExcptionRsCodes"].SplitString(",");
                    if (tokenExceptionResponseCodes.Contains(failedResponseModel.ResponseCode))
                    {
                        cacheService.RemoveKey("SwitchToken"); 
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Switch.Login", StringComparison.OrdinalIgnoreCase));
                        return;
                    }
                    message = await requestManager.GetThirdPartyResultMessages("Switch", failedResponseModel.ResponseCode);
                    dispatcherMessage.EndPointResponse = Result.Create(message);
                }
                dispatcherMessage.ContentType = Consts.ContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
