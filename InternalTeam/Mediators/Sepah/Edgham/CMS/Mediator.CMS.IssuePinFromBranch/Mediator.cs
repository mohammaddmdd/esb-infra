using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Polly;

namespace Mediator.CMS.IssuePinFromBranch
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            IssuePinFromBranchRequest requestItem = null;
            try
            {
                requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<IssuePinFromBranchRequest>();
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowData("input data is wrong");
                dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                CreateFailedResponse(dispatcherMessage,await requestManager.GetResultMessageByRsCode(1038));
            }
            if (requestItem != null)
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CMSHttpUsername"];
                var password = mediatorOptions["CMSHttpPassword"];

                dispatcherMessage.EndPointModel.QueryStrings.Add("serviceName", "issuePinFromBranch");
                dispatcherMessage.EndPointModel.QueryStrings.Add("userName", username);
                dispatcherMessage.EndPointModel.QueryStrings.Add("password", password);
                dispatcherMessage.EndPointModel.QueryStrings.Add("cardPAN", requestItem.cardPan);

                dispatcherMessage.EndPointModel.MethodName = "";
                dispatcherMessage.ContentType = "text/xml";
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
            {
                if (HttpStatusCode.RequestTimeout == dispatcherMessage.StatusCode)
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Time Out inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage,await requestManager.GetResultMessageByRsCode(804));
                }
                else
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Not Success inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage,await requestManager.GetResultMessageByRsCode(805));
                }
            }
            else
            {
                try
                {                    
                    string result;
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>())
                    .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<IssuePinFromBranchResponse>());

                    if(serializedResult is IssuePinFromBranchResponse castModel)
                    {
                        result = new
                        {
                            //EndPointResponse = castModel,
                            IsSuccess = await castModel.CmsRscodeKeyGenerator() == "Success-General",
                            castModel.Message,
                            RsCode = (await requestManager.MapRSCodeCMSToEdgham(castModel)).ToString(),
                            ResultData = new {castModel.Pin }
                        }.ToJson();
                    }
                    else
                    {
                        var generalModel = serializedResult as ResponseVO;
                        result = new
                        {
                            IsSuccess = false,
                            generalModel.Message,
                            RsCode = (await requestManager.MapRSCodeCMSToEdgham(generalModel)).ToString()
                        }.ToJson();
                    }
                   
                    dispatcherMessage.EndPointResponse = result;
                    dispatcherMessage.ContentType = "application/json";
                }
                catch (Exception ex)
                {
                    logger.MediatorOutFlowCatch(ex.Message, ex);
                    dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(0));
                }
            }
        }
        private void CreateFailedResponse(DispatcherMessage dispatcherMessage,Message message)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = "0",
            }.ToJson();            
            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
