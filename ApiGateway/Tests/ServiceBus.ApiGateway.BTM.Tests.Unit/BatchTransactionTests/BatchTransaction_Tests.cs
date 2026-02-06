using FakeItEasy;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared;
using ServiceBus.QueueProvider.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace ServiceBus.ApiGateway.BTM.Tests.Unit
{
    public class BatchTransaction_Tests
    {
        #region properties & constructors
        private ISingleTransactionProcessor _singleTransactionProcessor = A.Fake<ISingleTransactionProcessor>();
        private ILogger<BatchTransactionHandler> _logger = A.Fake<ILogger<BatchTransactionHandler>>();
        private ITransactionExceptionHandler _exceptionHandler = A.Fake<ITransactionExceptionHandler>();
        private IActiveMqDynamicHandler _activeMqHandler = A.Fake<IActiveMqDynamicHandler>();
        private IOptions<Configs.Options> _options;
        private const int _someDbId = 1;

        public BatchTransaction_Tests()
        {
            _options = A.Fake<IOptions<Configs.Options>>();

        }
        #endregion

        [Fact]
        public async Task If_BatchTransaction_Has_Not_Any_Item_To_Process_Then_It_Should_Consider_As_Completed_Process()
        {
            var sut = new BatchTransactionHandlerFactory(_singleTransactionProcessor, _exceptionHandler, _activeMqHandler, _logger);
            var batchTransaction = new BatchTransaction()
            {
                IsSync = false,
                ClientId = _someDbId,
                NMSCorrelationID = "SAMADZADEGAN152/NewWebApi:08c5493285ca49e0b192856b1856ee12-IntiateEsb",
            };
            await sut.HandleAsync(batchTransaction);
            batchTransaction.IsProcessCompleted.Should().BeTrue();
        }

        [Fact]
        public async Task If_All_BatchTransaction_Items_Processed_Successfully_Then_It_Should_Consider_As_Completed_Process()
        {
            var sut = new BatchTransactionHandlerFactory(_singleTransactionProcessor, _exceptionHandler, _activeMqHandler, _logger);
            var batchTransaction = new BatchTransaction()
            {
                IsSync = false,
                ClientId = _someDbId,
                NMSCorrelationID = "SAMADZADEGAN152/NewWebApi:08c5493285ca49e0b192856b1856ee12-IntiateEsb",
                ToProcess = new List<SingleTransaction>()
                {
                   new SingleTransaction(){}
                }
            };
            await sut.HandleAsync(batchTransaction);
            batchTransaction.IsProcessCompleted.Should().BeTrue();
        }

        [Fact]
        public async Task If_BatchTransaction_Failed_ToProcess_Then_It_Should_Then_It_Should_Requeue_It_To_Try_Again()
        {
            var activeMqHandler = A.Fake<IActiveMqHandler>();
            _exceptionHandler = new TransactionExceptionHandlerWrapper
                (
                   A.Fake<ILogger<TransactionExceptionHandler>>(),
                   A.Fake<IOptions<Configs.Options>>(),
                   activeMqHandler
                );
            var sut = new BatchTransactionHandlerFactory(_singleTransactionProcessor, _exceptionHandler, _activeMqHandler, _logger);

            var batchTransaction = new BatchTransaction()
            {
                IsSync = false,
                ClientId = _someDbId,
                NMSCorrelationID = ValidValues.CorrelationID,
                ToProcess = new List<SingleTransaction>()
                {
                   new SingleTransaction(){}
                }
            };
            A.CallTo(() => _singleTransactionProcessor.Process(A<SingleTransaction>.Ignored)).Throws<Exception>();

            await sut.HandleAsync(batchTransaction);
            A.CallTo(() => activeMqHandler.SendToQueue(
                                A<BatchTransaction>.That.Matches(transaction => transaction.NMSCorrelationID == ValidValues.CorrelationID),
                                QueueExecutorZoneManager.Get(ActiveMqQueueName.BtmException))).
                            MustHaveHappened(1, Times.Exactly);
        }

        //use repository to check db save
        //[Fact]
        //public async Task If_BatchTransaction_Failed_ToProcess_And_It_Reached_To_Max_Retry_Then_It_Should_Save_It_In_DataBase()
        //{
        //    var activeMqHandler = A.Fake<IActiveMqHandler>();
        //    var maxRetryCount = 1;
        //    _exceptionHandler = new TransactionExceptionHandlerWrapper
        //        (
        //           A.Fake<ILogger<TransactionExceptionHandler>>(),
        //           A.Fake<IOptions<Configs.Options>>(),
        //           activeMqHandler,
        //           maxRetryCount
        //        );

        //    var sut = new BatchTransactionHandlerFactory(_singleTransactionProcessor, _exceptionHandler, _activeMqHandler, _logger);

        //    var batchTransaction = new BatchTransaction()
        //    {
        //        IsSync = false,
        //        ClientId = _someDbId,
        //        NMSCorrelationID = ValidValues.CorrelationID,
        //        ToProcess = new List<SingleTransaction>()
        //        {
        //           new SingleTransaction(){}
        //        }
        //    };
        //    A.CallTo(() => _singleTransactionProcessor.Process(A<SingleTransaction>.Ignored)).Throws<Exception>();

        //    await sut.HandleAsync(batchTransaction);

        //    A.CallTo(() => activeMqHandler.SendToQueue(
        //                        A<BatchTransaction>.That.Matches(transaction => transaction.NMSCorrelationID == ValidValues.CorrelationID),
        //                        ActiveMqQueueName.BtmExceptionPool)).
        //                    MustHaveHappened(1, Times.Exactly);
        //}
    }
}
