using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.IranianRanking.ReceiveWithFileAggregator.Models;
using Mediator.Ex.IranianRanking.ReceiveWithFileAggregator.Shared;
using Mediator.Ex.IranianRanking.ReceiveWithFileAggregator.Models.SubModels;

//ESBEX-3096-//ESBEX-3651
namespace Mediator.Ex.IranianRanking.ReceiveWithFileAggregator
{
    class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var globalResponseInputRequests = dispatcherMessage.GlobalResponses.Select(a => a.Content.JsonDeserialize<GlobalResponseInputRequest>()).ToList();
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<List<InputRequest>>();
                
                var scoreReport = new List<ScoreReportResult>();
                for (var i = 0; i < globalResponseInputRequests.Count; i++)
                    scoreReport.Add(ScoreReportResult.Create(globalResponseInputRequests[i], inputRequest[i]));

                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                var result = Result.Create(message, scoreReport);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                throw new MediatorException(message.EnMessage, message.RsCode);
            }
        }
    }
}