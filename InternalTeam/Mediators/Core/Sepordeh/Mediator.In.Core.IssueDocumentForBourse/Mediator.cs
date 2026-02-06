using Mediator.In.Core.IssueDocumentForBourse.CommonHelpers;
using Mediator.In.Core.IssueDocumentForBourse.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.IssueDocumentForBourse
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                CommonHelper.ValidateRequest(inputRequestModel);
                OutputRequestModel.Create(inputRequestModel, dispatcherMessage);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = await requestManager.GetResultMessageByRsCode(responseModel.RsCode);
                if (responseModel !=null && responseModel.IsSuccess && responseModel.ResultData != null)
                {
                    if (responseModel.ResultData.Where(x => x.IsSuccess == false).Count() > 0)
                    {
                        List<ErrorItem> errorList = new List<ErrorItem>();
                        for (int i = 0; i < responseModel.ResultData.Count(); i++)
                        {
                            if(!responseModel.ResultData[i].IsSuccess)
                                errorList.Add(new ErrorItem {
                                Code = responseModel.ResultData[i].RsCode,
                                Desc = responseModel.ResultData[i].Message,
                                    ParamName = "AccountNumber[" + (i + 1) + "]",
                                    ParamPath = "DocumentItem.AccountNumber[" + (i + 1) + "]"
                                });
                        }
                        message = await requestManager.GetResultMessageByRsCode(1038);
                        dispatcherMessage.FlowState = false;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message , errorList);
                    }
                       
                   else if (responseModel.ResultData.Any(x => x.ResultData?.State != 2 ))
                    {
                        message = await requestManager.GetResultMessageByRsCode(4413);
                        List<ErrorItem> errorList = new List<ErrorItem>();
                        for (int i = 0; i < responseModel.ResultData.Count(); i++)
                        {
                            if (responseModel.ResultData[i].ResultData.State != 2)
                                errorList.Add(new ErrorItem
                                {
                                    Code = message.RsCode,
                                    Desc = message.FaMessage,
                                    ParamName = "AccountNumber[" + (i + 1) + "]",
                                    ParamPath = "DocumentItem.AccountNumber[" + (i + 1) + "]"
                                });
                        }
                        dispatcherMessage.FlowState = false;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, errorList);
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
