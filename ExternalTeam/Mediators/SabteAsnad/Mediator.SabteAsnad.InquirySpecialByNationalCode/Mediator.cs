using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.SabteAsnad.InquirySpecialByNationalCode.Models;
using HeaderHelper = Mediator.SabteAsnad.InquirySpecialByNationalCode.Helpers.HeaderHelper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.SabteAsnad.InquirySpecialByNationalCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var inputRequest = requestContents.JsonDeserialize<InquirySpecialByNationalCodeRequest>();

                var outputRequest = OutputRequest.Create(
                    dispatcherMessage.ApiOptions["SabteAsnadHttpUsername"],
                    dispatcherMessage.ApiOptions["SabteAsnadHttpPassword"],
                    inputRequest.NationalCode);

                if (dispatcherMessage.StaticValues["SabteAsnadGsbEnable"].ToSafeBool())
                {
                    var auth = $"{dispatcherMessage.ApiOptions["GsbUserNameSabtAsnad"]}:{dispatcherMessage.ApiOptions["GsbPasswordSabtAsnad"]}";
                    HeaderHelper.AddAuthHeader(dispatcherMessage, auth);
                }

                if (!string.IsNullOrEmpty(dispatcherMessage.StaticValues["SabteAsnadSoapActionNationalCode"]))
                    HeaderHelper.AddHeader(dispatcherMessage, "SOAPAction", dispatcherMessage.StaticValues["SabteAsnadSoapActionNationalCode"]);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml; charset=UTF-8";
            }
            catch (MediatorException me)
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
                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>())?.Body?.InquirySpecialByNationalCodeResponse?.InquirySpecialByNationalCodeResult;
                dispatcherMessage.EndPointResponse = response != null ? response.ToJson() : new InquirySpecialByNationalCodeResult().ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
