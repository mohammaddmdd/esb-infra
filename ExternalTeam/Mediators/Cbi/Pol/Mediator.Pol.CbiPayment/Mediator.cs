using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Options;
using Mediator.Pol.CbiPayment.Helpers;
using System.Collections.Generic;
using Mediator.Pol.CbiPayment.Models;

namespace Mediator.Pol.CbiPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>("PaymentXmlRequest");
                var poltoken = dispatcherMessage.GetExtraValue<string>("PolToken");

                ValidateRequest(dispatcherMessage, inputRequest, poltoken);
                
                await CreateRequestHeader(dispatcherMessage, logger, inputRequest, poltoken, dispatcherMessage.ApiOptions["PolPrivateKey"]);

                dispatcherMessage.SecondaryBodyBytes = inputRequest.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "";
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex.Message);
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
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                response.GregorianDate = dispatcherMessage.ResponseHeaders.FirstOrDefault(x => x.Key == "x-ip-date-time-gregorian").Value?.FirstOrDefault();
                response.SolarDate = dispatcherMessage.ResponseHeaders.FirstOrDefault(x => x.Key == "x-ip-date-time-solar").Value?.FirstOrDefault();

                dispatcherMessage.EndPointResponse = Result.Set(
                    await requestManager.GetResultMessageByRsCode(response.StatusCode == 200 ? 1 : 0),
                    response,
                    dispatcherMessage.GetExtraValue<string>("AcceptanceDateTime")).ToJson();
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private void ValidateRequest(DispatcherMessage dispatcherMessage, string inputRequest,string polToken)
        {
            if (string.IsNullOrEmpty(inputRequest))
                throw new MediatorException("EmptyReqXml", 0);

            if (!dispatcherMessage.RequestHeaders.ContainsKey("x-message-type"))
                throw new MediatorException("EmptyMessageType", 0);

            if (string.IsNullOrEmpty(polToken))
                throw new MediatorException("PolToken Empty", 0);
        }

        private async Task CreateRequestHeader(DispatcherMessage dispatcherMessage, ILogger logger, string inputRequest, string polToken,string polPrivate)
        {
            var headerKeyValues = new Dictionary<string, string>
            {
                {"Authorization", $"Bearer {polToken}"},
                {"x-message-signature", await new SignHelper().CreateSign(logger,inputRequest,polPrivate)}
            };

            CommonHelper.AddOrUpdateRange(dispatcherMessage, headerKeyValues);          
        }

        #endregion

    }
}
