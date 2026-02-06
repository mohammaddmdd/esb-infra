using Mediator.CMS.HotCard.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.CMS.HotCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsSyncQueueRequest = true;

                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                if (inputRequestModel.Cause == "1")
                {
                    dispatcherMessage.SetExtraValue("serviceName", "enableCardFromBranch");
                    // queue mode for future
                    //var outputRequestModel = EnableCardFromBranchOutputRequestModel.CreateRequestModelContent(inputRequestModel);
                    //dispatcherMessage.QueueRequest = EnableCardFromBranchOutputRequestModel.CreateRequestModelForQueue(dispatcherMessage, outputRequestModel);
                    //dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                    //{
                    //    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", "enableCardFromBranch")
                    //};


                    // queryString mode:
                    EnableCardFromBranchOutputRequestModel.CreateQueryStringRequest(dispatcherMessage, inputRequestModel);

                    dispatcherMessage.ContentType = "text/xml";
                }
                else
                {
                    dispatcherMessage.SetExtraValue("serviceName", "hotCardFromBranch");

                    var outputRequestModel = await HotCardFromBranchOutputRequestModel.CreateRequestModelContent(inputRequestModel, requestManager, dispatcherMessage);
                    dispatcherMessage.QueueRequest = HotCardFromBranchOutputRequestModel.CreateRequestModelForQueue(dispatcherMessage, outputRequestModel);
                    dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                    {
                        new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", "hotCardFromBranch")
                    };
                }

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
                var serviceCallName = dispatcherMessage.GetExtraValue<string>("serviceName");
                var message = await requestManager.GetResultMessageByRsCode(0);

                if (serviceCallName == "hotCardFromBranch")
                {
                    var responseModel = dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModel>();
                    if (responseModel == null)
                        throw new MediatorException("ResponseModelIsNull", 0);


                    if (responseModel.ServiceRsCode == 1)
                    {
                        message = await requestManager.GetResultMessageByRsCode(1);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessages("CMS", responseModel.ServiceRsCode.ToSafeString());
                        message.FaMessage = string.IsNullOrEmpty(responseModel.Message) ? message.FaMessage : responseModel.Message;

                    }
                }
                else
                {
                    var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>();
                    message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);
                    message.FaMessage = string.IsNullOrEmpty(response.Message) ? message.FaMessage : response.Message;
                }

                dispatcherMessage.EndPointResponse = ResultModel.Set(message);

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }

    }
}


