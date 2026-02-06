using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Models;
using Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Helpers.HeaderHelper;

namespace Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService) 
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.CreateRequest(inputRequest);

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.KeyToken, inputRequest.Token},
                    { ConstVariables.KeyTokenIssuer, dispatcherMessage.StaticValues[ConstVariables.ValueTokenIssuer] },
                };
                HeaderHelper.AddOrUpdateRange(dispatcherMessage, requestHeaders);


                dispatcherMessage.ContentType = "text/plain";
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService) 
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("ResponseNull",(int)ResultCodeTypes.UnknownError);

                var message = !response.HasError.GetValueOrDefault(true)
                    ? await requestManager.GetResultMessageByRsCode((int)ResultCodeTypes.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages("PodIpg", response?.ErrorCode.ToSafeString());

                List<string> duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.DuplicateCodes].ToSafeString().SplitString(",").ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)ResultCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response?.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToJson();

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
