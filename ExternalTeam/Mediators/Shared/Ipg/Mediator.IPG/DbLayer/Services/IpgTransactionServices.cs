using System;
using Mediator.IPG.Shareds;
using System.Threading.Tasks;
using System.Collections.Generic;
using Mediator.IPG.DbLayer.Models;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.Transaction;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.IPG.DbLayer.Services
{
    public class IpgTransactionServices : BasicService
    {
        public IpgTransactionServices(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService)
        {
        }

        public async Task<List<IpgTransaction>> GetByTrxId(string trxId)
        {
            DataBaseRequest dbReq = null;
            var dbType = dispatcherMessage.ApiOptions[SettingConst.DbKind];
            if (dbType.Equals("sql", StringComparison.OrdinalIgnoreCase))
            {
                dbReq = DataBaseRequest.Create(
                        command: "SELECT TOP 1 * FROM [TRANSACTION].IPGTRANSACTIONS WHERE TRANSACTIONID = @trxId AND BASEDATETIME >= DATEADD(DAY, -5, GETDATE()) ORDER BY BASEDATETIME DESC;",
                        commandOperator: DbCommandOperator.QueryAsync,
                        parameters: new Dictionary<string, object> { { "@trxId", trxId } }
                );
            }
            else
            {
                dbReq = DataBaseRequest.Create(
                        command: "SELECT * FROM (SELECT * FROM TRANSACTION.IPGTRANSACTIONS WHERE TRANSACTIONID = :trxId AND TRANSACTIONDATE >= SYSDATE - 5 ORDER BY TRANSACTIONDATE DESC) t WHERE ROWNUM = 1",
                        commandOperator: DbCommandOperator.QueryAsync,
                        parameters: new Dictionary<string, object> { { ":trxId", trxId } }
                );
            }

            var result = await dbManagement.Get(dbReq);

            return result?.JsonDeserialize<List<IpgTransaction>>();
        }
    }
}
