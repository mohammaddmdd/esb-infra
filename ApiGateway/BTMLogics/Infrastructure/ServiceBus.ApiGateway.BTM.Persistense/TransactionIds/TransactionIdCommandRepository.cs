using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.Persistense.EF._0_Shared.Command;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using BTM.Domain.TransactionIds;
using System.Linq;
using ServiceBus.ApiGateway.BTM.Domain;
using System;
using Microsoft.Extensions.Logging;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF.TransactionIds
{
    public class TransactionIdCommandRepository : EntityDuplicationProtecter<TransactionId>, ITransactionIdCommandRepository
    {
        #region properties & constructors
        private readonly TransactionsContext _context;
        private readonly Options _options;
        private ILogger _logger { get; }

        public TransactionIdCommandRepository(TransactionsContext context,
            Options options,
            ILogger<TransactionIdCommandRepository> logger)
        {
            _options = options;
            _context = context;
            _logger = logger;
        }
        #endregion

        public async Task<bool> AddIfNotExist(TransactionId transactionId, bool bypassTrxDate, string senderNodeKey, string nodeKey)
        {
            var res = await AddWithGaurdAsync(transactionId, _context, senderNodeKey, nodeKey);
            try
            {
                if (!res)
                {
                    var tId = _context.TransactionIds.FirstOrDefault(a => a.Id == transactionId.Id);
                    if (tId == null)
                        res = true;
                    else
                    {
                        if (bypassTrxDate || tId.InsertDate > _options.Btm.TrxArchiveDateTime)
                        {
                            var transaction = _context.Transactions.FirstOrDefault(a => a.TransactionId == transactionId.Id);
                            if (transaction == null)
                                res = true;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Try to recover Trx when trxId exists and Trx not found failed");
            }
            return res;
        }

        protected override Task Add(TransactionId transactionId, string senderNodeKey, string nodeKey, DateTime? senderNodeStartDateTime = null, DateTime? nodeStartDateTime = null)
        {
            var result = _context.TransactionIds.AddAsync(transactionId);

            return Task.FromResult(result);
        }
    }
}
