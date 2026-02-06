using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using MySqlX.XDevAPI;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class JolokiaConfiguration
    {
        public string Uri { get; set; }
        public string UserName { get; set; }
        public string PassWord { get; set; }
        public string Token { get; set; }
        public string TransactionQueueName { get; set; }
        public string ReverseInProgressQueueName { get; set; }

        public void Update(JolokiaConfiguration jolokiaConfiguration)
        {
            Uri = jolokiaConfiguration.Uri;
            UserName = jolokiaConfiguration.UserName;
            PassWord = jolokiaConfiguration.PassWord;
            Token = jolokiaConfiguration.Token;
            TransactionQueueName = jolokiaConfiguration.TransactionQueueName;
            ReverseInProgressQueueName = jolokiaConfiguration.ReverseInProgressQueueName;
        }
    }

    public class TransactionsFailedToProcessOverQueueService : ITransactionsFailedToProcessOverQueueService
    {
        #region properties & constructors
        private BaseContext _context;
        private readonly ILogger<TransactionsFailedToProcessOverQueueService> _logger;
        private readonly JolokiaConfiguration _jolokiaConfiguration;
        
        public TransactionsFailedToProcessOverQueueService(BaseContext context, 
            ILogger<TransactionsFailedToProcessOverQueueService> logger, JolokiaConfiguration jolokiaConfiguration)
        {
            _context = context;
            _context.ChangeTracker.AutoDetectChangesEnabled = true;
            _logger = logger;
            _jolokiaConfiguration = jolokiaConfiguration;
            
        }
        #endregion

        public Task<List<TransactionsFailedToProcessOverQueue>> Get(DateTime from, DateTime to, int maxPeriodDay)
        {
            var fromDate = new DateTime(from.Year, from.Month, from.Day, 0, 0, 0);
            var toDate = new DateTime(to.Year, to.Month, to.Day, 23, 59, 59);

            if ((toDate - fromDate).TotalDays - 1 > maxPeriodDay)
                throw new InvalidModelStateException($"to and from dates are not valid! max period day is {maxPeriodDay}", "", $"to and from dates are not valid! max period day is {maxPeriodDay}");

            return _context.TransactionsFailedToProcessOverQueues
                        .Where(trx => trx.InsertDate >= from && trx.InsertDate <= to)
                        .Select(trx => new TransactionsFailedToProcessOverQueue
                        {
                            CorrelationId = trx.CorrelationId,
                            ExecuterZone = trx.ExecuterZone,
                            Id = trx.Id,
                            InsertDate = trx.InsertDate,
                            RequestId = trx.RequestId,
                            TransactionId = trx.TransactionId,
                            TransactionKinds = trx.TransactionKinds
                        } )
                        .ToListAsync();
        }

        public Task<TransactionsFailedToProcessOverQueue> GetById(long id)
        {
            return _context.TransactionsFailedToProcessOverQueues
                        .FirstOrDefaultAsync(trx => trx.Id == id);
        }

        public async Task SendAsync(List<long> ids)
        {
            var failedToSendTrxs = await _context.TransactionsFailedToProcessOverQueues.Where(trx => ids.Contains(trx.Id)).ToListAsync();
            
            if (failedToSendTrxs.Count == 0) return;
            
            var tasks = new List<Task>();
            Parallel.ForEach(failedToSendTrxs,
                new ParallelOptions { MaxDegreeOfParallelism = 10 },
                async batchTrx => {
                    var task = SendMessage(batchTrx);
                    tasks.Add(task);
                    await task;  
                });
            
            await Task.WhenAll(tasks);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                _logger.LogInformation(ex, $"Can not remove sent failedToSendTrxs with reqId :{string.Join(",", failedToSendTrxs.Select(trx => trx.RequestId))}");
            }
        }

        
        private async Task SendMessage(TransactionsFailedToProcessOverQueue batchTrx)
        {
            try
			{
				var stringContent = new StringContent(batchTrx.BatchTransaction, Encoding.UTF8, "application/json");

				var uri = GetUri(batchTrx);
				HttpResponseMessage response;
				using (var httpClient = new HttpClient())
				{
					httpClient.DefaultRequestHeaders.Add("Authorization", $"Basic {_jolokiaConfiguration.Token}");

					response = await httpClient.PostAsync(uri, stringContent);
				}

				if (response.IsSuccessStatusCode && response.StatusCode == HttpStatusCode.OK)
				{
					_context.TransactionsFailedToProcessOverQueues.Remove(batchTrx);
					return;
				}

				_logger.LogWarning($"Can not send failedToSendTrx to queue with reqId :{batchTrx.RequestId} - resultCode : {response?.StatusCode} - resultContent :{response?.Content} ");
			}
			catch (Exception ex)
            {
                _logger.LogInformation(ex, $"Can not send failedToSendTrx to queue with reqId :{batchTrx.RequestId}");
            }
        }

		private Uri GetUri(TransactionsFailedToProcessOverQueue batchTrx)
		{
			var uriAndQueuename = batchTrx.TransactionKinds == TransactionKind.ReverseInProgressTransaction.ToString()
								? string.Format(_jolokiaConfiguration.Uri, _jolokiaConfiguration.ReverseInProgressQueueName)
								: string.Format(_jolokiaConfiguration.Uri, _jolokiaConfiguration.TransactionQueueName);

			var uri = new Uri($"{uriAndQueuename}RequestId={batchTrx.RequestId}&Correlation_ID={batchTrx.CorrelationId}");
			return uri;
		}
	}
}
