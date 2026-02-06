using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SharedLibrary_Temp;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.Domain;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._0_Shared.Query
{
    public class BaseQueryRepo
    {
        private readonly Options _options;
        protected readonly QueryContext Context;
        protected readonly ArchiveContext ArchiveContext;

        public BaseQueryRepo(Options options,
            QueryContext context, ArchiveContext archiveContext)
        {
            _options = options;
            Context = context;
            ArchiveContext = archiveContext;
        }
        public TransactionsContext GetDbContextByTid(TransactionsContext transactionsContext, ArchiveContext archiveContext, string transactionId, bool bypassTrxDate)
        {
            if (bypassTrxDate)
                return transactionsContext;

            var trxPart = transactionId.Split("-").ToList();
            switch (trxPart.Count)
            {
                case 3:
                    var tid = transactionsContext.TransactionIds.FirstOrDefault(a => a.Id == transactionId);
                    if (tid == null)
                        return transactionsContext;

                    return tid.InsertDate <= _options.Btm.TrxArchiveDateTime ? archiveContext : transactionsContext;

                case 4:
                    if (new string(trxPart[2].Take(17).ToArray()).ToDateTimeWithFormat("yyyyMMddHHmmssfff", out var dateTimePart) && dateTimePart <= _options.Btm.TrxArchiveDateTime)
                        return archiveContext;

                    return transactionsContext;
                default:
                    return transactionsContext;
            }
        }

        public async Task<List<TransactionsContext>> GetDbContextsByTids(TransactionsContext transactionsContext, ArchiveContext archiveContext, List<string> transactionIds, bool bypassTrxDate)
        {
            if (bypassTrxDate)
                return new List<TransactionsContext> { transactionsContext };

            TransactionsContext current = null;
            ArchiveContext arch = null;
            var fourPartTidDatetimes = transactionIds
                .Where(a => a.Split('-').Length == 4)
                .Select(a => a.Split("-")[2]).Distinct().ToList();
            var threePartTids = transactionIds.Where(a => a.Split('-').Length == 3).Distinct().ToList();

            foreach (var datetime in fourPartTidDatetimes)
            {
                var isDateValid = new string(datetime.Take(17).ToArray()).ToDateTimeWithFormat("yyyyMMddHHmmssfff", out var dateTimePart);
                if (!isDateValid)
                {
                    current = transactionsContext;

                    if (arch != null && current != null)
                        return new List<TransactionsContext> { arch, current };
                }

                if (dateTimePart <= _options.Btm.TrxArchiveDateTime)
                    arch = archiveContext;
                else
                    current = transactionsContext;

                if (arch != null && current != null)
                    return new List<TransactionsContext> { arch, current };
            }

            if (threePartTids.Any())
            {
                var tids = await transactionsContext.Transactions.Where(a => threePartTids.Any(b => b == a.TransactionId))
                    .AsNoTracking()
                    .ToListAsync();

                foreach (var tid in tids)
                {
                    if (tid.InsertDate <= _options.Btm.TrxArchiveDateTime)
                        arch = archiveContext;
                    else
                        current = transactionsContext;

                    if (arch != null && current != null)
                        return new List<TransactionsContext> { arch, current };
                }
            }


            var res = new List<TransactionsContext>();
            if (arch != null)
                res.Add(archiveContext);

            if (current != null)
                res.Add(transactionsContext);

            return res;

        }

        public List<TransactionsContext> GetDbContextsByDate(TransactionsContext transactionsContext, ArchiveContext archiveContext, bool bypassTrxDate, DateTime? fromDate = null, DateTime? toDate = null)
        {
            if (bypassTrxDate)
                return new List<TransactionsContext> { transactionsContext };

            var contexts = new List<TransactionsContext>();

            if (fromDate == null || fromDate <= _options.Btm.TrxArchiveDateTime)
                contexts.Add(archiveContext);

            if (toDate == null || toDate > _options.Btm.TrxArchiveDateTime)
                contexts.Add(transactionsContext);
            return contexts;
        }
    }
}
