using Mediator.In.Ach.SearchGroupPayaDetails.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Ach.SearchGroupPayaDetails.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var resultModel = new ResultModel { ResultData = new ResultDataModel { SearchGroupPaya = new List<ResultSearchGroupPaya>() } };

                var coreResponse = dispatcherMessage.GetExtraValue<string>($"Response-Mediator.In.Core.SearchGroupPayaDetails".ToUpper());
                if (!string.IsNullOrEmpty(coreResponse))
                {
                    var coreResponseModel = coreResponse.JsonDeserialize<ResultModel>();
                    if (coreResponseModel.IsSuccess && coreResponseModel.ResultData != null && coreResponseModel.ResultData.SearchGroupPaya.Any())
                    {
                        resultModel.ResultData.SearchGroupPaya.AddRange(coreResponseModel.ResultData.SearchGroupPaya);
                    }
                }

                var achResponse = dispatcherMessage.GetExtraValue<string>($"Response-Mediator.In.Ach.SearchGroupPayaDetails.Start".ToUpper());
                if (!string.IsNullOrEmpty(achResponse))
                {
                    var achResponseModel = achResponse.JsonDeserialize<ResultModel>();
                    if (achResponseModel.IsSuccess && achResponseModel.ResultData != null && achResponseModel.ResultData.SearchGroupPaya.Any())
                    {
                        resultModel.ResultData.SearchGroupPaya.AddRange(achResponseModel.ResultData.SearchGroupPaya);
                    }
                }

                Message message;
                if (resultModel.ResultData.SearchGroupPaya.Any())
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    resultModel.SetMessage(message);
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(1122);
                    resultModel.SetMessage(message);
                }

                dispatcherMessage.EndPointResponse = resultModel.ToJson();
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
    }
}