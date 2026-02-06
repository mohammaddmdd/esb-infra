using System;
using System.Linq;
using System.Threading.Tasks;
using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ORMProvider.Interfaces;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.DB
{
    public class DbRequestHandler : IDbRequestHandler
    {
        private readonly ILogger<DbRequestHandler> _logger;
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;
        private readonly IActiveMqHandler _activeMqHandler;

        public DbRequestHandler(ILogger<DbRequestHandler> logger, IDataBaseEngineHandler dataBaseEngineHandler, IActiveMqHandler activeMqHandler)
        {
            _logger = logger;
            _dataBaseEngineHandler = dataBaseEngineHandler;
            _activeMqHandler = activeMqHandler;
        }
        public async Task<ResponseMessage> ProcessDbRequest(ExternalRequestModel model)
        {	
			_logger.LogDebug($@"Start Proc DbReq.");
            ResponseMessage responseMessage = null;

            try
            {
                if (!model.IsDirectCall)
                {
                    var response = await _dataBaseEngineHandler.ComputeAsync(model.DbRequest);

                    if (model.WaitForResponse)
                    {
                        model.TextMessage.NMSReplyTo = _activeMqHandler.GetDestinationReply(GetQueueNameByRefNumber(model.TextMessage.NMSCorrelationID));
                        var replyModel = ActiveMqProcessMessage.Create(model.RequestId, model.TextMessage, response.ToSafeJson());
                        var flagResponse = await _activeMqHandler.ReplyResponseToQueue(replyModel);

                        _logger.LogInformation(!flagResponse
                            ? $@"RId : {model.RequestId} -- failed DbRes Reply Sender."
                            : $@"RId : {model.RequestId} -- Success DbRes Reply Sender.");
                    }
                    else
                        _logger.LogInformation($@"Sender Set Config NoReply Res {response.ToSafeJson()}.");
                }
                else
                {
                    if (model.WaitForResponse)
                    {
                        var response = await _dataBaseEngineHandler.ComputeAsync(model.DbRequest);
                        responseMessage = ResponseMessage.Create(response);
                    }
                    else
                    {
                        _ = _dataBaseEngineHandler.ComputeAsync(model.DbRequest);
                        responseMessage = new ResponseMessage
                        {
                            IsSuccessStatusCode = true,
                            HttpStatusCode = (int)HttpStatusCode.OK
                        };
                    }
                }

                return responseMessage;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return responseMessage;
            }
        }

        private string GetQueueNameByRefNumber(string coRelationId)
        {
            return coRelationId.SplitString(":").FirstOrDefault();
        }
    }
}
