using Mediator.Ex.Newspaper.RemoveNationalId.Helpers;
using Mediator.Ex.Newspaper.RemoveNationalId.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Xml;
using EsbResult = Mediator.Ex.Newspaper.RemoveNationalId.Models.Result;

namespace Mediator.Ex.Newspaper.RemoveNationalId
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var newsUsername = CommonHelper.GetConfig(dispatcherMessage, "NewsUsername");
                var newsPassword = CommonHelper.GetConfig(dispatcherMessage, "NewsPassword");
            // var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            //var requestItem = requestContents.JsonDeserialize<IRequestCacheHandler>();
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(newsUsername, newsPassword, inputRequest);

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(outputRequest);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", 4129);

                dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse.Replace("&lt;", "<").Replace("&gt;", ">");
                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
                var codeElement = xmlDoc.GetElementsByTagName("code");
                var resultCode = string.Empty;

                if (codeElement.Count > 0)
                    resultCode = codeElement.Item(0).InnerText;

                var rsCode = resultCode == "ok" ? 1 : 0;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                var result = EsbResult.Create(message);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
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

