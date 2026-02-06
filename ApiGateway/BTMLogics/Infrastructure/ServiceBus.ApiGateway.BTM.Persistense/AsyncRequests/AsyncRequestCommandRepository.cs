using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.AsyncRequests;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Persistense.EF._0_Shared.Command;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF.AsyncRequests
{
    public class AsyncRequestCommandRepository : EntityDuplicationProtecter<AsyncRequest>, IAsyncRequestCommandRepository
    {
        #region properties & constructors

        private readonly TransactionsContext _context;

        public AsyncRequestCommandRepository(TransactionsContext context)
        {
            _context = context;
        }
        #endregion

        public async Task<AsyncRequest> GetByTrackerIdAsync(string trackerId)
        {
            return await _context.AsyncRequests.FirstOrDefaultAsync(a => a.TrackerId == trackerId);
        }

        public async Task<bool> AddIfNotExist(AsyncRequest asyncRequest, string senderNodeKey, string nodeKey)
        {
            return await AddWithGaurdAsync(asyncRequest, _context, senderNodeKey, nodeKey);
        }

        public async Task<int> Update()
        {
            return await _context.SaveChangesAsync();
        }

        protected override Task Add(AsyncRequest asyncRequest, string senderNodeKey, string nodeKey, DateTime? senderNodeStartDateTime = null, DateTime? nodeStartDateTime = null)
        {
            var result = _context.AsyncRequests.AddAsync(asyncRequest); ;
            return Task.FromResult(result);
        }

        public IQueryable<AsyncRequest> GetByNodeAddressAsync(string nodeAddress)
        {
            return _context.AsyncRequests.Where(a => a.AsyncQAddress == nodeAddress);

        }
    }
}
