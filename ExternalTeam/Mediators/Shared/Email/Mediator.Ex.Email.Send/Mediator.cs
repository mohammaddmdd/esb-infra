using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Email.Send.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Text;
using System.Linq;

namespace Mediator.Ex.Email.Send
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                InputRequest inputRequest;
                var reqBody = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (!string.IsNullOrEmpty(reqBody))
                    inputRequest = reqBody.JsonDeserialize<InputRequest>();
                else
                {
                    if (dispatcherMessage.MultipartContents == null || !dispatcherMessage.MultipartContents.Any())
                        logger.MediatorInFlowData("MultipartContentsNull");
                    var sb = new StringBuilder();
                    foreach (var item in dispatcherMessage.MultipartContents.Where(w => w.Value.PropType == MultipartPropType.Text))                    
                        sb.AppendLine($"key:{item.Key} - val:{item.Value.ContentString}");
                                        
                    logger.MediatorInFlowData(sb.Length!=0 ? sb.ToString() : "Input Empty");

                    inputRequest = InputRequest.SetAndValidate(dispatcherMessage.MultipartContents, dispatcherMessage.ApiOptions["TotalSizeEmailAttachmentsMb"].ToSafeInt()); 
                }

                dispatcherMessage.RequestMode = ProxyReqKind.MailRequest;
                dispatcherMessage.MailRequest = MailRequestModel.Create(
                    inputRequest.From,
                    inputRequest.To,
                    inputRequest.Subject,
                    inputRequest.Body,
                    string.IsNullOrEmpty(inputRequest.ConnectionName) ? dispatcherMessage.GetEndPoint().TrimEnd('/') : inputRequest.ConnectionName,
                    inputRequest.Password,
                    inputRequest.Attachments,
                    inputRequest.ConnectionTimeOut,
                    inputRequest.Bcc,
                    inputRequest.Cc,
                    inputRequest.SmtpHost,
                    inputRequest.Port,
                    inputRequest.UseSsl);               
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
                var message = await requestManager.GetResultMessageByRsCode(dispatcherMessage.IsSuccessStatusCode ? 1 : 0);
                dispatcherMessage.EndPointResponse = Result.Create(message).ToJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
