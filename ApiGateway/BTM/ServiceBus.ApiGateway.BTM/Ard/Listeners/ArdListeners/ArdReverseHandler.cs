using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using System;
using System.Linq;
using BTM.ApplicationService.Temp.Business;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using BTM.Domain.ArdPayments.Entities;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;

namespace ServiceBus.ApiGateway.BTM.Ard.Listeners.ArdListeners
{
    public class ArdReverseHandler : JobMessageHandler<ReverseArdPaymentMessage>
    {
        #region properties & constructors
        private readonly ILogger<ArdReverseHandler> _logger;
        private readonly IGeneralReverseManager _generalReverseManager;
        private readonly TransactionsContext _context;
        private readonly IActiveMqHandler _activeMqHandler;
        private readonly Configs.Options _options;

        public ArdReverseHandler(ILogger<ArdReverseHandler> logger, IGeneralReverseManager generalReverseManager,
            Configs.Options options, TransactionsContext dbContext, IActiveMqHandler activeMqHandler) : base(logger)
        {
            _logger = logger;
            _options = options;
            _generalReverseManager = generalReverseManager;
            _context = dbContext;
            _activeMqHandler = activeMqHandler;
        }
        #endregion

        protected override async Task Handle(ReverseArdPaymentMessage reverseArdMessage)
        {
            ArdPaymentInvoice pendingPayment = null;
            try
            {
                if (string.IsNullOrWhiteSpace(reverseArdMessage?.RequestId))
                {
                    _logger.LogError("reverseArdMessage with no requestIdd");
                    return;
                }

                _logger.LogInformation($"proccessing reverArd message begins - RId- {reverseArdMessage.RequestId}");

                pendingPayment = await _context.ArdPaymentInvoices.FirstOrDefaultAsync(a => a.TokenId == reverseArdMessage.RequestId);

                if (pendingPayment == null || pendingPayment.TransferState != (int)ArdInvoiceTransferState.VerifyPending)
                {
                    _logger.LogInformation($"ArdPaymentInvoices with tokenId: {reverseArdMessage.RequestId} not found or it's state was not verifyPending!");
                    return;
                }

                if (Expired(pendingPayment))
                {
                    //await SetAsPoisionedPill(reverseArdMessage);
                    _logger.LogInformation($"reverArd message expired - RId- {reverseArdMessage.RequestId}");
                    return;
                }

                await Reverse(pendingPayment);
                _logger.LogInformation($"proccessing reverArd message completed - RId- {reverseArdMessage.RequestId}");
                //await Retry(reverseArdMessage);
            }
            catch (DbUpdateConcurrencyException)
            {
                _logger.LogError($"concurrency issue: RId- {reverseArdMessage.RequestId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ard- reqId : {reverseArdMessage.RequestId}");
                //await Retry(reverseArdMessage);
            }
        }

        #region private methods

        //protected override async Task SetAsPoisionedPill(ReverseArdPaymentMessage message) 
        //{
        //    await _activeMqHandler.SendToQueue(message.ToSafeJson(), ActiveMqQueueName.ArdExceptionPool, message.RequestId, retryCount);
        //}

        //private async Task Retry(ReverseArdPaymentMessage message) 
        //{
        //    await _activeMqHandler.SendToQueue(message.ToSafeJson(), ActiveMqQueueName.ArdExceptions, message.RequestId, retryCount);
        //}

        private async Task<bool> Reverse(ArdPaymentInvoice pendingPayment)
        {
            var ardTrans = _context.ArdTransactions
                   .Include(i => i.Transaction)
                   .Where(a => a.TokenId == pendingPayment.TokenId &&
                               !string.IsNullOrEmpty(a.RequestId) &&
                               a.State == ArdInvoiceTransferState.VerifyPending)
                   .OrderByDescending(a => a.InsertDate);

            if (!ardTrans.Any())
                return false;

            var transRevResult = false;

            foreach (var ardTran in ardTrans)
            {
                var ardReverseManager = _generalReverseManager.GetArdReverseManager();
                var doReverse = await ardReverseManager.DoReverseVer02(ardTran.RequestId, ardTran.TransactionId, ardTran.TransactionId);

                if (!doReverse.IsSuccess)
                {
                    transRevResult = false;
                    break;
                }

                ardTran.Transaction.State = TransactionState.Reversed;
                ardTran.Transaction.TransactionKindReversed = TransactionKind.ArdPayment.ToString();
                ardTran.Transaction.ReversedObject = doReverse.ReverseResult.ToSafeJson();
                pendingPayment.SecondDocNumber = ((ArdReverseResult)doReverse.ReverseResult).SecondDocNumber;
                transRevResult = true;
            }

            if (transRevResult)
            {
                pendingPayment.TransferState = (int)ArdInvoiceTransferState.ReverseSucceeded;
                await _context.SaveChangesAsync();
            }

            return transRevResult;
        }

        private bool Expired(ArdPaymentInvoice pendingPayment)
        {
            return !(pendingPayment.ExpirationTime.AddHours(_options.Job.Ard.MaximumCareTime) > DateTime.Now &&
                     pendingPayment.ExpirationTime < DateTime.Now);
        }

        #endregion
    }
}
