using System;
using System.Threading;
using System.Threading.Tasks;
using Apache.NMS;
using Apache.NMS.Util;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TransactionService.Data;
using Newtonsoft.Json;
using TransactionService.DomainModels;
using StackExchange.Redis.Extensions.Core.Abstractions;
using System.Linq;
using TransactionService.Models;

namespace TransactionService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IOptions<QueueConfiguration> _options;
        private readonly IRedisCacheClient _redis;

        public Worker(ILogger<Worker> logger, IOptions<QueueConfiguration> options, IRedisCacheClient redis)
        {
            _logger = logger;
            _options = options;
            _redis = redis;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            //while (!stoppingToken.IsCancellationRequested)
            {
                //Uri connecturi = new Uri("activemq:tcp://10.100.8.22:12345");
                //IConnectionFactory factory = new NMSConnectionFactory(connecturi);
                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                //await Task.Delay(1000, stoppingToken);

                try
                {
                    Uri connecturi = new Uri(_options.Value.ConnectionUri);
                    IConnectionFactory factory = new NMSConnectionFactory(connecturi);
                    IConnection connection = factory.CreateConnection();
                    ISession session = connection.CreateSession(AcknowledgementMode.ClientAcknowledge);
                    IDestination destination = SessionUtil.GetDestination(session, _options.Value.QueueName);
                    IMessageConsumer consumer = session.CreateConsumer(destination);
                    connection.Start();

                    consumer.Listener += async delegate (IMessage message)
                    {
                        var _message = message as ITextMessage;
                        try
                        {
                            _logger.LogInformation(_message.Text);
                            if (_message == null)
                            {

                            }
                            else
                            {
                                var transaction = JsonConvert.DeserializeObject<DomainTransaction>(_message.Text);
                                var data = _message.Properties["data"].ToString();
                                var datatype = _message.Properties["datatype"].ToString();
                                switch (datatype)
                                {

                                    case "ArdTransaction":
                                        await AddOrUpdateArdTransaction(transaction, data).
                                        ContinueWith(async (antecedent) =>
                                        {
                                            if (antecedent.IsCompletedSuccessfully && antecedent.Result)
                                                await RemoveTransactionFromCache(transaction);

                                        }).ConfigureAwait(false);
                                        break;
                                    case "CancelTransaction":
                                        await AddOrUpdateCancelTransaction(transaction, data).
                                        ContinueWith(async (antecedent) =>
                                        {
                                            if (antecedent.IsCompletedSuccessfully && antecedent.Result)
                                                await RemoveTransactionFromCache(transaction);

                                        }).ConfigureAwait(false);
                                        break;
                                    case "ReverseJobInfo":
                                        await AddReverseJobInfo(transaction, data);
                                        break;
                                    default:
                                        break;
                                }

                            }
                            message.Acknowledge();
                        }
                        catch (Exception exception)
                        {
                            ResendMsg(session, _message);
                        }
                    };
                }
                catch (Exception exception)
                {
                    throw;
                }
            }
        }

        private async Task<bool> RemoveTransactionFromCache(DomainTransaction transaction)
        {
            //var item = await _redis.Db0.GetAsync<string>("Transaction:3109:3cbec36b-4120-ea11-8144-0050569c3669");
            return await _redis.Db0.RemoveAsync($"Transaction:{transaction.ClientId}:{transaction.TransactionId}");
        }

        private async Task<bool> AddOrUpdateArdTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            try
            {
                var transactionObject = JsonConvert.DeserializeObject<DomainArdTransaction>(transactionObjectString);
                using (TransactionsContext context = new TransactionsContext())
                {
                    var _transaction = context.Transactions.SingleOrDefault(t => t.TransactionId == transaction.TransactionId);
                    if (_transaction != null)
                    {
                        var _ardTransaction = new Models.ArdTransaction
                        {
                            TotalAmount = transactionObject.Amount,
                            RsCode = transactionObject.RsCode,
                            TransactionCode = transactionObject.TransactionCode,
                            DestinationTransferInfoList = transactionObject.DestAccList,
                            DocNumber = transactionObject.DocNumber,
                            EscrowAccountNumber = transactionObject.EscrowAccNo,
                            PaymentId = transactionObject.PaymentId,
                            SecondDocNumber = transactionObject.SecondDocNumber,
                            SecondPaymentId = transactionObject.SecondPaymentId,
                            SourceAccountNumber = transactionObject.SrcAccNo,
                            TransferResult = transactionObject.TransferState,
                            ErrorCode = transactionObject.ErrorCode,
                            IsSuccess = transactionObject.IsSuccess,
                            Message = transactionObject.Message,
                            BillSerialNumber = transactionObject.BillSerialNumber,
                            SecondaryBillSerialNumber = transactionObject.SecondaryBillSerialNumber,
                            TransactionId = _transaction.TransactionId
                        };
                        context.ArdTransactions.Add(_ardTransaction);
                    }
                    else
                    {
                        _transaction = new Models.Transaction
                        {
                            ClientId = transaction.ClientId,
                            TransactionId = transaction.TransactionId,
                            State = (short)transaction.State,
                            TransactionDate = DateTime.Now
                        };
                        var _ardTransaction =
                        new Models.ArdTransaction
                        {
                            TotalAmount = transactionObject.Amount,
                            RsCode = transactionObject.RsCode,
                            TransactionCode = transactionObject.TransactionCode,
                            DestinationTransferInfoList = transactionObject.DestAccList,
                            DocNumber = transactionObject.DocNumber,
                            EscrowAccountNumber = transactionObject.EscrowAccNo,
                            PaymentId = transactionObject.PaymentId,
                            SecondDocNumber = transactionObject.SecondDocNumber,
                            SecondPaymentId = transactionObject.SecondPaymentId,
                            SourceAccountNumber = transactionObject.SrcAccNo,
                            TransferResult = transactionObject.TransferState,
                            ErrorCode = transactionObject.ErrorCode,
                            IsSuccess = transactionObject.IsSuccess,
                            Message = transactionObject.Message,
                            BillSerialNumber = transactionObject.BillSerialNumber,
                            SecondaryBillSerialNumber = transactionObject.SecondaryBillSerialNumber,
                            TransactionId = _transaction.TransactionId
                        };
                        context.Transactions.Add(_transaction);
                        context.ArdTransactions.Add(_ardTransaction);
                    }
                    var result = await context.SaveChangesAsync();
                    return result > 0;
                }
            }
            catch (Exception exception)
            {
                throw;
            }
        }

        private async Task<bool> AddOrUpdateCancelTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            try
            {
                var transactionObject = JsonConvert.DeserializeObject<DomainCancelTransaction>(transactionObjectString);
                using (TransactionsContext context = new TransactionsContext())
                {
                    var _transaction = context.Transactions.SingleOrDefault(t => t.TransactionId == transaction.TransactionId);
                    if (_transaction != null)
                    {
                        var _cancelTransaction = new Models.CancelTransaction
                        {
                            RetryCount = 0,
                            TransactionId = transaction.TransactionId
                        };
                        context.CancelTransactions.Add(_cancelTransaction);
                    }
                    else
                    {
                        _transaction = new Models.Transaction
                        {
                            ClientId = transaction.ClientId,
                            TransactionId = transaction.TransactionId,
                            State = (short)transaction.State,
                            TransactionDate = DateTime.Now
                        };
                        var cancelTransaction = new Models.CancelTransaction
                        {
                            RetryCount = 0,
                            TransactionId = transaction.TransactionId
                        };
                        context.Transactions.Add(_transaction);
                        context.CancelTransactions.Add(cancelTransaction);
                    }
                    var result = await context.SaveChangesAsync();
                    return result > 0;
                }

            }
            catch (Exception exception)
            {

                throw;
            }
        }

        private async Task<bool> AddReverseJobInfo(DomainTransaction transaction, string transactionObjectString)
        {
            var transactionObject = JsonConvert.DeserializeObject<DomainReverseJobInfo>(transactionObjectString);
            using (TransactionsContext context = new TransactionsContext())
            {
                var reverseJobInfo = new ReverseJobInfo()
                {
                    RetryCount = 0,
                    TransactionId = transactionObject.TransactionId
                };
                context.ReverseJobInfos.Add(reverseJobInfo);
                var result = await context.SaveChangesAsync();
                return result > 0;
            }
        }

        private static void ResendMsg(ISession session, IMessage msg)
        {
            //var deadLetterQueue = new Apache.NMS.ActiveMQ.Commands.ActiveMQQueue("ActiveMQ.DLQ");
            //IMessageProducer producer = session.CreateProducer(deadLetterQueue);
            //producer.Send(msg);
        }
    }
}

