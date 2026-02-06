using Mediator.In.SSO.BankSign.Helpers;
using Mediator.In.SSO.BankSign.Models;
using Microsoft.Extensions.Logging;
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
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks;

namespace Mediator.In.SSO.BankSign
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.GetAuthorization(dispatcherMessage);
                OutputRequestModel.SetEndPoint(dispatcherMessage, inputRequestModel);
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(dispatcherMessage, inputRequestModel, dispatcherMessage.Client?.OrganizationCodes[0]);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";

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
                Message message;
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                message = await requestManager.GetThirdPartyResultMessages("SSO", responseModel?.RsCode.ToSafeString());

                if (message.RsCode != 1)
                {

                    if (!string.IsNullOrEmpty(responseModel?.ErrorMessage?.Message))
                    {
                        message.FaMessage = responseModel?.ErrorMessage?.Message;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                }

            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
