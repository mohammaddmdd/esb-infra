using Mediator.In.Satna.SearchSatnaDetails.Aggregator.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Satna.SearchSatnaDetails.Aggregator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var aggregateResponseModel = new ResponseModel { ResultData = new List<ResponseDetails>() };
                var count = 0;
                var responseSearchSatnaDetailsFromCore = dispatcherMessage.GetExtraValue<string>($"RESPONSE-Mediator.In.Satna.SearchSatnaDetailsFromCore".ToUpper());
                if (!string.IsNullOrEmpty(responseSearchSatnaDetailsFromCore))
                {
                    var responseSearchSatnaDetailsFromCoreModel = responseSearchSatnaDetailsFromCore.JsonDeserialize<ResponseModel>();

                    if (responseSearchSatnaDetailsFromCoreModel.ResultData != null && responseSearchSatnaDetailsFromCoreModel.ResultData.Any())
                    {
                        aggregateResponseModel.ResultData.AddRange(responseSearchSatnaDetailsFromCoreModel.ResultData);
                        count = responseSearchSatnaDetailsFromCoreModel.ResultData.Count;
                    }
                }

                var responseSearchSatnaDetails = dispatcherMessage.GetExtraValue<string>($"RESPONSE-Mediator.In.Satna.SearchSatnaDetails".ToUpper());
                if (!string.IsNullOrEmpty(responseSearchSatnaDetails))
                {
                    var responseSearchSatnaDetailsModel = responseSearchSatnaDetails.JsonDeserialize<ResponseModel>();

                    if (responseSearchSatnaDetailsModel.ResultData != null && responseSearchSatnaDetailsModel.ResultData.Any())
                    {
                        aggregateResponseModel.ResultData.AddRange(responseSearchSatnaDetailsModel.ResultData);
                        count += aggregateResponseModel.ResultData.Count;
                    }
                }

                if (aggregateResponseModel.ResultData.Any())
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, count, aggregateResponseModel);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(1122);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, 0);
                }

                dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
                {
                    {
                        "IsFromNewSatna",
                        new string[]
                        {
                            dispatcherMessage.GetExtraValue<bool>("FromNewSatna").ToSafeString()
                        }
                    }
                };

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