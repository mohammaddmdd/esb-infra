using Mediator.IPG.DbLayer.Models;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Mediator.IPG.DbLayer.Services
{
    public class TerminalServices : BasicService
    {
        public TerminalServices(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService)
        {
        }

        public async Task<List<Terminal>> GetByTermId(long termId)
        {
            DataBaseRequest dbReq = null;
            var dbType = dispatcherMessage.ApiOptions[SettingConst.DbKind];
            if (dbType.Equals("sql", StringComparison.OrdinalIgnoreCase))
            {
                dbReq = DataBaseRequest.Create(
                        command: "select * from dbo.Terminals where TermID=@termId",
                        commandOperator: DbCommandOperator.QueryAsync,
                        parameters: new Dictionary<string, object> { { "@termId", termId } }
                );
            }
            else
            {
                dbReq = DataBaseRequest.Create(
                        command: "select * from dbo.Terminals where TermID=:termId",
                        commandOperator: DbCommandOperator.QueryAsync,
                        parameters: new Dictionary<string, object> { { ":termId", termId } }
                );
            }

            var result = await dbManagement.Get(dbReq);

            return result?.JsonDeserialize<List<Terminal>>();
        }
    }
}
