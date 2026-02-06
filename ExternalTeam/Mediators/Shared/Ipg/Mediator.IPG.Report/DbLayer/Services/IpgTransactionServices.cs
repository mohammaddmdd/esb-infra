using Mediator.IPG.Report.Shared;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Report.DbLayer.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using IpgTransaction = Mediator.IPG.Report.DbLayer.Models.IpgTransaction;

namespace Mediator.IPG.Report.DbLayer.Services
{
    public class IpgTransactionServices : BasicService
    {
        public IpgTransactionServices(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService)
        {
        }

        public async Task<List<IpgTransaction>> GetByTrxId(string trxId)
        {
            DataBaseRequest dbReq = null;
            var dbType = dispatcherMessage.ApiOptions[MediatorConst.DbKind];
            if (dbType.Equals("sql", StringComparison.OrdinalIgnoreCase))
            {
                dbReq = DataBaseRequest.Create(
                        command: "SELECT TOP 1 * FROM [TRANSACTION].IPGTRANSACTIONS WHERE TRANSACTIONID = @trxId ORDER BY BASEDATETIME DESC;",
                        commandOperator: DbCommandOperator.QueryAsync,
                        parameters: new Dictionary<string, object> { { "@trxId", trxId } }
                );
            }
            else
            {
                dbReq = DataBaseRequest.Create(
                        command: @"SELECT ipg.AMOUNT,ipg.MASKEDCARDNUMBER,ipg.REFERENCENUMBER,ipg.SEQCOUNTER,ipg.TRANSACTIONID,
			                              ipg.TERMID,ipg.UNQREFERENCENUMBER,ipg.TRANSACTIONDATE,ipg.TRANSACTIONTYPE  AS TransKind,ipg.ISSUCCESS,transfer.CLIENTIP,transfer.DESCARDNAME AS DestCardName
                                   FROM TRANSACTION.IPGTRANSACTIONS ipg
                                   LEFT JOIN TRANSACTION.IPGTRANSFERCARDDETAILS transfer 
                                   ON ipg.TRANSACTIONID = transfer.TRANSACTIONID                           
                                   WHERE ipg.TRANSACTIONID = :TrxId",
                        commandOperator: DbCommandOperator.QueryAsync,
                        parameters: new Dictionary<string, object> { { ":trxId", trxId } }
                );
            }

            var result = await dbManagement.Get(dbReq);            

            return result?.JsonDeserialize<List<IpgTransaction>>();
        }
    }
}
