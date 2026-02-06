using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.GetCardInformation.ValidateClient
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestItem = requestContents.JsonDeserialize<Request>();

            var mainAccountNumber = dispatcherMessage.GetExtraValue<string>("MainAccountNumber");
            var nationalCode = dispatcherMessage.GetExtraValue<string>("NationalCode");
            var mobileNumber = dispatcherMessage.GetExtraValue<string>("MobileNumber");

            if (string.IsNullOrEmpty(mainAccountNumber) || string.IsNullOrEmpty(nationalCode) || string.IsNullOrEmpty(mobileNumber) ||
                !string.IsNullOrEmpty(requestItem.ClientMobileNumber) && requestItem.ClientMobileNumber.Length != 11 ||
                !string.IsNullOrEmpty(requestItem.NationalCode) && !double.TryParse(requestItem.NationalCode, out double _nationalCode) ||
                !double.TryParse(requestItem.ClientMobileNumber, out double _cardHolderMobileNo)
                )
                throw new MediatorException("Invalid data", 1038);

            //if (!Enum.IsDefined(typeof(ModernTerminal), requestItem.Terminal))
            //    throw new MediatorException("Terminal is invalid", 1038);

            if (!Enum.IsDefined(typeof(LanguageEnum), requestItem.Language))
                throw new MediatorException("Language is invalid", 1038);

            if (!string.IsNullOrEmpty(requestItem.NationalCode))
                if (nationalCode != requestItem.NationalCode)
                    throw new MediatorException("The NationalCode does not match", 1736);

            if (mobileNumber != requestItem.ClientMobileNumber)
            {
                var shahkarRequest = new ShahkarRequest
                {
                    identificationNo = nationalCode,
                    identificationType = 0,
                    serviceNumber = requestItem.ClientMobileNumber,
                    requestId = "0",
                    serviceType = 2
                };

                dispatcherMessage.SecondaryBodyBytes = shahkarRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;                
            }
            else
            {
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.IsPreMediationStep = true;
            }            
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.SetExtraValue("ShahkarRequest", dispatcherMessage.EndPointResponse);
                dispatcherMessage.SetExtraValue("ShahkarResponse", dispatcherMessage.EndPointResponse);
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
