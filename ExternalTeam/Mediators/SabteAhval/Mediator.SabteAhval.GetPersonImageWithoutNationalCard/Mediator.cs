using Mediator.SabteAhval.GetPersonImageWithoutNationalCard.Shared;
using Mediator.SabteAhval.GetPersonImageWithoutNationalCard.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Linq;
using System.Xml;
using System;

namespace Mediator.SabteAhval.GetPersonImageWithoutNationalCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var options = dispatcherMessage.ApiOptions;
                var outputRequest = OutputRequest.Create(inputRequest,
                                                         options[MediatorConst.PublicSabteAhvalUserName],
                                                         options[MediatorConst.PublicSabteAhvalPassword],
                                                         options[MediatorConst.PublicSabteAhvalkeyhanUserId],
                                                         options[MediatorConst.PublicSabteAhvalkeyhanSerialKey]);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Result result;
                Message message;

                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
                var messageList = xmlDoc.GetElementsByTagName("messageList");
                var image = xmlDoc.GetElementsByTagName("image");
                var errorMessageList = xmlDoc.GetElementsByTagName("errorMessageList");
                
                if (errorMessageList.Count > 0)
                {
                    var errorItem = errorMessageList.Cast<XmlNode>().FirstOrDefault(q => !string.IsNullOrEmpty(q.InnerText))?.InnerXml;
                    message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, errorItem);
                    result = Result.Create(message);                    
                }
                else if (messageList.Count <= 1 && string.IsNullOrEmpty(messageList[0]?.InnerText) && image.Count > 0)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Create(message, image[0].InnerText);                                        
                }
                else
                {
                    var errorItem = messageList.Cast<XmlNode>().FirstOrDefault(q => !string.IsNullOrEmpty(q.InnerText))?.InnerXml;
                    message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, errorItem);
                    result = Result.Create(message);                    
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();                
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
