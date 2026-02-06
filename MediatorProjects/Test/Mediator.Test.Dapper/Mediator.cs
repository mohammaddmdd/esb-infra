using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Test.Dapper
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var req = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            dispatcherMessage.IsSyncQueueRequest = req.IsSync;

            if (req.DbType.ToLower().Contains("my"))
                SendToMySql(dispatcherMessage, req);
            else
                SendToSql(dispatcherMessage, req);
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.EndPointResponse = dispatcherMessage.IsSuccessStatusCode
                ? ResponseModel.Set(await requestManager.GetResultMessageByRsCode(1)).ToSafeJson()
                : ResponseModel.Set(await requestManager.GetResultMessageByRsCode(0)).ToSafeJson();
            dispatcherMessage.ContentType = "application/json";
        }

        private void SendToMySql(DispatcherMessage dispatcherMessage, RequestModel req)
        {
            dispatcherMessage.DbRequest = DbRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: "MasterMySql",
                timeOut: 120,
                maxRetryCount: 2,
                commandText: @"INSERT INTO outbound_messages( event_types_id, message_id, from_mobile_number, source_ton, dest_mobile_number, message_body, status, due_date, ticket, registered_delivery, creation_date, sendtype, retrycount, selection_id, UDH, DCS, Priority, RETRY) 
                                                    VALUES ( @event_types_id, @message_id, @from_mobile_number, @source_ton, @dest_mobile_number, @message_body, @status, @due_date, @ticket, @registered_delivery, @creation_date, @sendtype, @retrycount, @selection_id, @UDH, @DCS, @Priority, @RETRY);",
                //  SELECT LAST_INSERT_ID();",
                parameters: new Dictionary<string, object>()
                {
                    {"event_types_id",1},
                    {"message_id",1},
                    {"from_mobile_number" ,"09127235099"},
                    {"source_ton" , 1},
                    {"dest_mobile_number" , "09021414362"},
                    {"message_body" , "Send from ESB"},
                    {"status" , ""},
                    {"due_date" , "2011-01-01 00:00:01"},
                    {"ticket" , ""},
                    {"registered_delivery" , 1},
                    {"creation_date" , "2011-01-01 00:00:01"},
                    {"sendtype" , ""},
                    {"retrycount" , 0},
                    {"selection_id",0},
                    {"UDH" , ""},
                    {"DCS", 0},
                    {"Priority" , 5},
                    {"RETRY" , 5}
                },
                commandOperator: DbCommandOperator.ExecuteAsync
            );
        }

        private void SendToSql(DispatcherMessage dispatcherMessage, RequestModel req)
        {
            dispatcherMessage.DbRequest = DbRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: "MasterSql",
                timeOut: 120,
                maxRetryCount: 2,
                commandText: @"INSERT INTO SendSms (SmsBody,SenderMobile,ReciverMobile,SmsType) VALUES (@SmsBody,@SenderMobile,@ReciverMobile,@SmsType);",
                //SELECT @@IDENTITY;",
                parameters: new Dictionary<string, object>()
                {
                    {"SmsBody","TestESB"},
                    {"SenderMobile" ,"09127235099"},
                    {"ReciverMobile" , "09021414362"},
                    {"SmsType" , 1}
                },
                dbKind: DbKind.Sql,
                commandOperator: DbCommandOperator.ExecuteAsync,
                useSingletonConnection: req.IsSingle
            );
        }

    }

    public class RequestModel
    {
        public string DbType { get; set; }
        public bool IsSync { get; set; }
        public bool IsSingle { get; set; }
    }
}