using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.SabteAsnad.InquirySpecialByArchiveName.Models;
using HeaderHelper = Mediator.SabteAsnad.InquirySpecialByArchiveName.Helpers.HeaderHelper;

namespace Mediator.SabteAsnad.InquirySpecialByArchiveName
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var inputRequest = requestContents.JsonDeserialize<InquirySpecialByArchiveNameRequest>();

                var outputRequest = OutputRequest.Create(
                    dispatcherMessage.ApiOptions["SabteAsnadHttpUsername"],
                    dispatcherMessage.ApiOptions["SabteAsnadHttpPassword"],
                    inputRequest.Name);

                if (dispatcherMessage.StaticValues["SabteAsnadGsbEnable"].ToSafeBool())
                {
                    var auth = $"{dispatcherMessage.ApiOptions["GsbUserNameSabtAsnad"]}:{dispatcherMessage.ApiOptions["GsbPasswordSabtAsnad"]}";
                    HeaderHelper.AddAuthHeader(dispatcherMessage, auth);
                }

                if (!string.IsNullOrEmpty(dispatcherMessage.StaticValues["SabteAsnadSoapActionArchiveName"]))
                    HeaderHelper.AddHeader(dispatcherMessage, "SOAPAction", dispatcherMessage.StaticValues["SabteAsnadSoapActionArchiveName"]);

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
                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>())?.Body?.InquirySpecialByArchiveNameResponse?.InquirySpecialByArchiveNameResult;
                dispatcherMessage.EndPointResponse = response != null ? response.ToJson() : new InquirySpecialByArchiveNameResult().ToJson();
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
