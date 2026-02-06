//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using ServiceBus.ApiGateway.BTM.Business;
//using ServiceBus.ApiGateway.BTM.Data;
//using ServiceBus.ApiGateway.BTM.DomainModels;
//using ServiceBus.ApiGateway.BTM.Services.ServiceManagerBases.LogicProcessors;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using ServiceBus.ApiGateway.Core.Business.Mediator;

//namespace ServiceBus.ApiGateway.BTM.Services.ArdManagerServices
//{
//    public class ArdLogicProcessorOrig : IServiceLogicProcessor<ArdServiceOptions>, IDisposable
//    {
//        private ArdServiceOptions _options;
//        private readonly ILogger<ArdLogicProcessorOrig> _logger;
//        private readonly IGeneralReverseManager _generalReverseManager;
//        private readonly TransactionsContext _dataContext;

//        public ArdLogicProcessorOrig(ILogger<ArdLogicProcessorOrig> logger, 
//            IGeneralReverseManager generalReverseManager, TransactionsContext dbContext)
//        {
//            _logger = logger;
//            _dataContext = dbContext;
//            _generalReverseManager = generalReverseManager;
//        }

//        public async Task Process(object state)
//        {
//            _logger.LogInformation("ArdManager DoAct func started.");
//            try
//            {
                
//                    var pendingPayments = await _dataContext.ArdPaymentInvoices.Where(a =>
//                        a.TransferState == (int)ArdInvoiceTransferState.VerifyPending &&
//                        a.ExpirationTime.AddHours(_options.MaximumCareTime) > DateTime.Now &&
//                        a.ExpirationTime < DateTime.Now).ToListAsync();

//                    _logger.LogInformation($"ArdVerifyPending RevCount:{pendingPayments.Count}.");

//                    bool transRevResult;
//                    foreach (var pendingPayment in pendingPayments)
//                    {
//                        var ardTrans = _dataContext.ArdTransactions
//                            .Include(i => i.Transaction)
//                            .Where(a => a.TokenId == pendingPayment.TokenId && !string.IsNullOrEmpty(a.RequestId) && a.State == ArdInvoiceTransferState.VerifyPending)
//                            .OrderByDescending(a => a.InsertDate);

//                        if (!ardTrans.Any())
//                            continue;

//                        transRevResult = false;

//                        foreach (var ardTran in ardTrans)
//                        {
//                            var ardReverseManager = _generalReverseManager.GetArdReverseManager();
//                            var doReverse = await ardReverseManager.DoReverseVer02(ardTran.RequestId, ardTran.TransactionId, ardTran.TransactionId);

//                            if (!doReverse.IsSuccess)
//                            {
//                                transRevResult = false;
//                                break;
//                            }

//                            ardTran.Transaction.State = TransactionState.Reversed;
//                            ardTran.Transaction.TransactionKindReversed = TransactionKind.ArdPayment.ToString();
//                            ardTran.Transaction.ReversedObject = doReverse.ReverseResult.ToSafeJson();
//                            pendingPayment.SecondDocNumber = ((ArdReverseResult)doReverse.ReverseResult).SecondDocNumber;
//                            transRevResult = true;
//                        }

//                        if (transRevResult)
//                        {
//                            pendingPayment.TransferState = (int)ArdInvoiceTransferState.ReverseSucceeded;
//                            await _dataContext.SaveChangesAsync();
//                        }
//                    }
                
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, ex.Message);
//            }
//            finally
//            {
//                DisposeDbContext();

//            }
//            _logger.LogInformation("ArdMgr DoAct finished.");
//        }

//        public void SetOptionData(ArdServiceOptions options)
//        {
//            if (options == null)
//                throw new NotSupportedException();

//            _options = options;
//        }

//        public ArdServiceOptions GetOptions()
//        {
//            return _options;
//        }
//        protected virtual void DisposeDbContext()
//        {
//            _dataContext?.Dispose();
//        }

//        public void Dispose()
//        {
//            _dataContext.Dispose();
//        }
//    }
//}