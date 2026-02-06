using FakeItEasy;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace ServiceBus.ApiGateway.BTM.Tests.Unit
{
    public class BatchTransaction_With_sync_Reply_Tests
    {
        #region properties & constructors
        private ISingleTransactionProcessor _singleTransactionProcessor = A.Fake<ISingleTransactionProcessor>();
        private ILogger<BatchTransactionHandler> _logger = A.Fake<ILogger<BatchTransactionHandler>>();
        private ITransactionExceptionHandler _exceptionHandler = A.Fake<ITransactionExceptionHandler>();
        private IActiveMqDynamicHandler _activeMqHandler = A.Fake<IActiveMqDynamicHandler>();
        private const int _someDbId = 1;

        #endregion

        [Fact]
        public async Task If_BatchTransaction_Set_To_Send_Reply_As_Sync_When_Process_Is_Success_Then_It_Should_Send_Reply_To_Sender_Message()
        {
            var sut = new BatchTransactionHandlerFactory(_singleTransactionProcessor, _exceptionHandler, _activeMqHandler, _logger);
            var requestId = ValidValues.RequestId;
            var correlationId = ValidValues.CorrelationID;

            var batchTransaction = new BatchTransaction()
            {
                IsSync = true,
                ClientId = _someDbId,
                NMSCorrelationID = correlationId,
                RequestId = requestId
            };
            await sut.HandleAsync(batchTransaction);

            A.CallTo(() => _activeMqHandler
                            .ReplyToQueue(A<QueueReplyMessage>.That.Matches(message =>
                                                message.RequestId == requestId &&
                                                message.NMSCorrelationID == correlationId)))
                            .MustHaveHappened(1, Times.Exactly);
            batchTransaction.IsProcessCompleted.Should().BeTrue();

        }

        [Fact]
        public async Task If_BatchTransaction_Set_To_Send_Reply_As_Sync_When_Process_Is_UnSuccess_Then_It_Should_NOT_Send_Any_Reply_To_Sender_Message()
        {
            var sut = new BatchTransactionHandlerFactory(_singleTransactionProcessor, _exceptionHandler, _activeMqHandler, _logger);
            var requestId = ValidValues.RequestId;
            var correlationId = ValidValues.CorrelationID;

            var batchTransaction = new BatchTransaction()
            {
                IsSync = true,
                ClientId = _someDbId,
                NMSCorrelationID = correlationId,
                RequestId = requestId,
                IsProcessCompleted = false,
                ToProcess = new List<SingleTransaction> { new SingleTransaction() }
            };

            A.CallTo(() => _singleTransactionProcessor.Process(A<SingleTransaction>.Ignored)).Throws<Exception>();
            await sut.HandleAsync(batchTransaction);

            A.CallTo(() => _activeMqHandler.ReplyToQueue(A<QueueReplyMessage>.Ignored)).MustNotHaveHappened();
            batchTransaction.IsProcessCompleted.Should().BeFalse();

        }
    }
}

