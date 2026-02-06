
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Microsoft.Extensions.Logging;
using Mediator.Pichak.IssueChequeEnd.Models;

namespace Mediator.Pichak.IssueChequeEnd
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseList = dispatcherMessage.GlobalResponses.Select(a => a.Content.JsonDeserialize<PureResultModel>()).ToList();
                var globalReq = dispatcherMessage.GlobalInputBody.JsonDeserialize<RequestModel[]>();
                logger.MediatorInFlowData("Req count" + globalReq.Count());
                logger.MediatorInFlowData("Res count" + responseList.Count);
                var resultData = new List<ResultData>();
                foreach (var item in responseList)
                {
                        var index = responseList.IndexOf(item);
                        resultData.Add(new ResultData
                        {
                            IsSuccess = item.IsSuccess,
                            Message = item.Message,
                            RsCode = item.RsCode,
                            RequestTraceId = item.ResultData?.RequestTraceId,
                            BankCode =  globalReq[index].BankCode,
                            SayadId =  globalReq[index].SayadId
                        });
                }
                var message = await requestManager.GetResultMessageByRsCode(1);
                var endPointResponse = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage,
                    ResultData = resultData
                };
                
                dispatcherMessage.EndPointResponse = endPointResponse.ToJson();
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
    }
}
