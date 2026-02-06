using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Shaparak.GetTransactionInquiryAcquirerOrIssuer
{
    public class FlowTest : MediatorInitializer<Mediator.Shaparak.GetTransactionInquiryAcquirerOrIssuer.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequestInquiryAcquirer()
        {
            var shaparaktid = "1234567890";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ShaparakTid"":""" + shaparaktid + @"""}");
            DispatcherMessage.MediatorNamespaces = new CustomList<string>
            {
                "Mediator.Shaparak.GetTransactionInquiryAcquirerOrIssuer",
                "Mediator.Shaparak.TransactionInquirySyncAcquirer",
                "Mediator.Shaparak.TransactionInquirySync"
            };

            DispatcherMessage.RequestZones = new List<ActiveMqQueueName>
            {
                ActiveMqQueueName.Dmz,
                ActiveMqQueueName.Dmz,
                ActiveMqQueueName.Dmz
            };

            DispatcherMessage.SkipProviderErrors = new List<int> { 0, 0, 0};

            DispatcherMessage.MediadtorEndPoints = new List<string>
            {
                "http://localhost:12000",
                "http://localhost:12000",
                "http://localhost:12000"
            };

            DispatcherMessage.MediatorRegexs = new List<List<MediatorRegexSmallModel>>
            {
                new List<MediatorRegexSmallModel>(),
                new List<MediatorRegexSmallModel>(),
                new List<MediatorRegexSmallModel>()
            };


            DispatcherMessage.Irreversibles = new List<int> { 0, 0, 0};

            DispatcherMessage.RequestTimeouts = new List<TimeSpan>
            {
                TimeSpan.Zero,
                TimeSpan.Zero,
                TimeSpan.Zero
            };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.True(DispatcherMessage.MediatorNamespaces.Count == 2);
            Assert.Contains("Mediator.Shaparak.GetTransactionInquiryAcquirerOrIssuer", DispatcherMessage.MediatorNamespaces);
            Assert.Contains("Mediator.Shaparak.TransactionInquirySyncAcquirer", DispatcherMessage.MediatorNamespaces);
            Assert.DoesNotContain("Mediator.Shaparak.TransactionInquirySync", DispatcherMessage.MediatorNamespaces);
        }

        [Fact]
        public async Task Mediator_ValidRequestInquiryIssuer()
        {
            var shaparaktid = "";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ShaparakTid"":""" + shaparaktid + @"""}");
            DispatcherMessage.MediatorNamespaces = new CustomList<string>
            {
                "Mediator.Shaparak.GetTransactionInquiryAcquirerOrIssuer",
                "Mediator.Shaparak.TransactionInquirySyncAcquirer",
                "Mediator.Shaparak.TransactionInquirySync"
            };

            DispatcherMessage.RequestZones = new List<ActiveMqQueueName>
            {
                ActiveMqQueueName.Dmz,
                ActiveMqQueueName.Dmz,
                ActiveMqQueueName.Dmz
            };

            DispatcherMessage.SkipProviderErrors = new List<int> { 0, 0, 0 };

            DispatcherMessage.MediadtorEndPoints = new List<string>
            {
                "http://localhost:12000",
                "http://localhost:12000",
                "http://localhost:12000"
            };

            DispatcherMessage.MediatorRegexs = new List<List<MediatorRegexSmallModel>>
            {
                new List<MediatorRegexSmallModel>(),
                new List<MediatorRegexSmallModel>(),
                new List<MediatorRegexSmallModel>()
            };


            DispatcherMessage.Irreversibles = new List<int> { 0, 0, 0 };

            DispatcherMessage.RequestTimeouts = new List<TimeSpan>
            {
                TimeSpan.Zero,
                TimeSpan.Zero,
                TimeSpan.Zero
            };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.True(DispatcherMessage.MediatorNamespaces.Count == 2);
            Assert.Contains("Mediator.Shaparak.GetTransactionInquiryAcquirerOrIssuer", DispatcherMessage.MediatorNamespaces);
            Assert.Contains("Mediator.Shaparak.TransactionInquirySync", DispatcherMessage.MediatorNamespaces);
            Assert.DoesNotContain("Mediator.Shaparak.TransactionInquirySyncAcquirer", DispatcherMessage.MediatorNamespaces);
        }

    }
}
