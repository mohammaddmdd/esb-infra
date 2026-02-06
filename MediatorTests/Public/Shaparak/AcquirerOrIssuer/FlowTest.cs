//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading.Tasks;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using ServiceBus.ApiGateway.Core.Business.Models;
//using UnitTest.Infrastructure;
//using Xunit;

//namespace MediatorTests.Public.Shaparak.AcquirerOrIssuer
//{
//    public class FlowTest : MediatorInitializer<Mediator.Shaparak.AcquirerOrIssuer.Mediator>
//    {
//        [Fact]
//        public async Task Mediator_ValidRequestInquiryAcquirer()
//        {
//            var cardId = "1234567890";
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardId"":""" + cardId + @"""}");
//            DispatcherMessage.MediatorNamespaces=new CustomList<string>
//            {
//                "Mediator.Shaparak.AcquirerOrIssuer",
//                "Mediator.Shaparak.CardHolderInquirySyncAcquirer",
//                "Mediator.Shaparak.CardHolderInquirySyncStart",
//                "Mediator.IpgApi.GetCardInformation",
//                "Mediator.Shaparak.CardHolderInquirySyncEnd"
//            };

//            DispatcherMessage.RequestZones=new List<ActiveMqQueueName>
//            {
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz
//            };

//            DispatcherMessage.SkipProviderErrors=new List<int> {0,0,0,0,0};

//            DispatcherMessage.MediadtorEndPoints=new List<string>
//            {
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000"
//            };

//            DispatcherMessage.MediatorRegexs=new List<List<MediatorRegexSmallModel>>
//            {
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>()
//            };


//            DispatcherMessage.Irreversibles=new List<int> {0,0,0,0,0 };

//            DispatcherMessage.RequestTimeouts = new List<TimeSpan>
//            {
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero
//            };

//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            Assert.True(DispatcherMessage.IsPreMediationStep);
//            Assert.True(DispatcherMessage.MediatorNamespaces.Count==2);
//            Assert.Contains("Mediator.Shaparak.AcquirerOrIssuer", DispatcherMessage.MediatorNamespaces);
//            Assert.Contains("Mediator.Shaparak.CardHolderInquirySyncAcquirer", DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.Shaparak.CardHolderInquirySyncStart",DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.IpgApi.GetCardInformation", DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.Shaparak.CardHolderInquirySyncEnd", DispatcherMessage.MediatorNamespaces);
//        }

//        [Fact]
//        public async Task Mediator_ValidRequestInquiryIssuer()
//        {
//            var cardId = "6104337847588405";
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""SourcePAN"":""" + cardId + @"""}");
//            DispatcherMessage.MediatorNamespaces = new CustomList<string>
//            {
//                "Mediator.Shaparak.AcquirerOrIssuer",
//                "Mediator.Shaparak.CardHolderInquirySyncAcquirer",
//                "Mediator.Shaparak.CardHolderInquirySyncStart",
//                "Mediator.IpgApi.GetCardInformation",
//                "Mediator.Shaparak.CardHolderInquirySyncEnd"
//            };

//            DispatcherMessage.RequestZones = new List<ActiveMqQueueName>
//            {
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz
//            };

//            DispatcherMessage.SkipProviderErrors = new List<int> { 0, 0, 0, 0, 0 };

//            DispatcherMessage.MediadtorEndPoints = new List<string>
//            {
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000"
//            };

//            DispatcherMessage.MediatorRegexs = new List<List<MediatorRegexSmallModel>>
//            {
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>()
//            };


//            DispatcherMessage.Irreversibles = new List<int> { 0, 0, 0, 0, 0 };

//            DispatcherMessage.RequestTimeouts = new List<TimeSpan>
//            {
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero
//            };

//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            Assert.True(DispatcherMessage.IsPreMediationStep);
//            Assert.True(DispatcherMessage.MediatorNamespaces.Count == 4);
//            Assert.Contains("Mediator.Shaparak.AcquirerOrIssuer", DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.Shaparak.CardHolderInquirySyncAcquirer", DispatcherMessage.MediatorNamespaces);
//            Assert.Contains("Mediator.Shaparak.CardHolderInquirySyncStart", DispatcherMessage.MediatorNamespaces);
//            Assert.Contains("Mediator.IpgApi.GetCardInformation", DispatcherMessage.MediatorNamespaces);
//            Assert.Contains("Mediator.Shaparak.CardHolderInquirySyncEnd", DispatcherMessage.MediatorNamespaces);
//        }

//        [Fact]
//        public async Task Mediator_ValidRequestTransactionWithoutVerifyAcquirer()
//        {
//            var cardId = "1234567890";
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardId"":""" + cardId + @"""}");
//            DispatcherMessage.MediatorNamespaces = new CustomList<string>
//            {
//                "Mediator.Shaparak.AcquirerOrIssuer",
//                "Mediator.Shaparak.CardTransferSyncAcquirer",
//                "Mediator.Shaparak.CardTransferSyncStart",
//                "Mediator.IpgApi.TransferCardToCard",
//                "Mediator.Shaparak.CardTransferSyncEnd",
//                "Mediator.Shaparak.TransferConfirmationSyncAcquirer"
//            };

//            DispatcherMessage.RequestZones = new List<ActiveMqQueueName>
//            {
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz
//            };

//            DispatcherMessage.SkipProviderErrors = new List<int> { 0, 0, 0, 0, 0,0 };

//            DispatcherMessage.MediadtorEndPoints = new List<string>
//            {
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000"
//            };

//            DispatcherMessage.MediatorRegexs = new List<List<MediatorRegexSmallModel>>
//            {
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>()
//            };


//            DispatcherMessage.Irreversibles = new List<int> { 0, 0, 0, 0, 0, 0 };

//            DispatcherMessage.RequestTimeouts = new List<TimeSpan>
//            {
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero
//            };

//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            Assert.True(DispatcherMessage.IsPreMediationStep);
//            Assert.True(DispatcherMessage.MediatorNamespaces.Count == 2);
//            Assert.Contains("Mediator.Shaparak.AcquirerOrIssuer", DispatcherMessage.MediatorNamespaces);
//            Assert.Contains("Mediator.Shaparak.CardTransferSyncAcquirer", DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.Shaparak.CardTransferSyncStart", DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.IpgApi.TransferCardToCard", DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.Shaparak.CardTransferSyncEnd", DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.Shaparak.TransferConfirmationSyncAcquirer", DispatcherMessage.MediatorNamespaces);
//        }

//        [Fact]
//        public async Task Mediator_ValidRequestTransactionWithVerifyAcquirer()
//        {
//            var cardId = "1234567890";
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
//                                                                        ""AutoVerify"":true,	                                                              
//	                                                                    ""CardId"":""" + cardId + @"""
//                                                                    }"
//            );
//            DispatcherMessage.MediatorNamespaces = new CustomList<string>
//            {
//                "Mediator.Shaparak.AcquirerOrIssuer",
//                "Mediator.Shaparak.CardTransferSyncAcquirer",
//                "Mediator.Shaparak.CardTransferSyncStart",
//                "Mediator.IpgApi.TransferCardToCard",
//                "Mediator.Shaparak.CardTransferSyncEnd",
//                "Mediator.Shaparak.TransferConfirmationSyncAcquirer"
//            };

//            DispatcherMessage.RequestZones = new List<ActiveMqQueueName>
//            {
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz
//            };

//            DispatcherMessage.SkipProviderErrors = new List<int> { 0, 0, 0, 0, 0, 0 };

//            DispatcherMessage.MediadtorEndPoints = new List<string>
//            {
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000"
//            };

//            DispatcherMessage.MediatorRegexs = new List<List<MediatorRegexSmallModel>>
//            {
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>()
//            };


//            DispatcherMessage.Irreversibles = new List<int> { 0, 0, 0, 0, 0, 0 };

//            DispatcherMessage.RequestTimeouts = new List<TimeSpan>
//            {
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero
//            };

//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            Assert.True(DispatcherMessage.IsPreMediationStep);
//            Assert.True(DispatcherMessage.MediatorNamespaces.Count == 3);
//            Assert.Contains("Mediator.Shaparak.AcquirerOrIssuer", DispatcherMessage.MediatorNamespaces);
//            Assert.Contains("Mediator.Shaparak.CardTransferSyncAcquirer", DispatcherMessage.MediatorNamespaces);
//            Assert.Contains("Mediator.Shaparak.TransferConfirmationSyncAcquirer", DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.Shaparak.CardTransferSyncStart", DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.IpgApi.TransferCardToCard", DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.Shaparak.CardTransferSyncEnd", DispatcherMessage.MediatorNamespaces);
//        }

//        [Fact]
//        public async Task Mediator_ValidRequestTransferIssuer()
//        {
//            var cardId = "1234567890";
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""SourcePAN"":""" + cardId + @"""}");
//            DispatcherMessage.MediatorNamespaces = new CustomList<string>
//            {
//                "Mediator.Shaparak.AcquirerOrIssuer",
//                "Mediator.Shaparak.CardTransferSyncAcquirer",
//                "Mediator.Shaparak.CardTransferSyncStart",
//                "Mediator.IpgApi.TransferCardToCard",
//                "Mediator.Shaparak.CardTransferSyncEnd",
//                "Mediator.Shaparak.TransferConfirmationSyncAcquirer"
//            };

//            DispatcherMessage.RequestZones = new List<ActiveMqQueueName>
//            {
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz
//            };

//            DispatcherMessage.SkipProviderErrors = new List<int> { 0, 0, 0, 0, 0, 0 };

//            DispatcherMessage.MediadtorEndPoints = new List<string>
//            {
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000"
//            };

//            DispatcherMessage.MediatorRegexs = new List<List<MediatorRegexSmallModel>>
//            {
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>()
//            };


//            DispatcherMessage.Irreversibles = new List<int> { 0, 0, 0, 0, 0, 0 };

//            DispatcherMessage.RequestTimeouts = new List<TimeSpan>
//            {
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero
//            };

//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            Assert.True(DispatcherMessage.IsPreMediationStep);
//            Assert.True(DispatcherMessage.MediatorNamespaces.Count == 4);
//            Assert.Contains("Mediator.Shaparak.AcquirerOrIssuer", DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.Shaparak.CardTransferSyncAcquirer", DispatcherMessage.MediatorNamespaces);
//            Assert.Contains("Mediator.Shaparak.CardTransferSyncStart", DispatcherMessage.MediatorNamespaces);
//            Assert.Contains("Mediator.IpgApi.TransferCardToCard", DispatcherMessage.MediatorNamespaces);
//            Assert.Contains("Mediator.Shaparak.CardTransferSyncEnd", DispatcherMessage.MediatorNamespaces);
//            Assert.DoesNotContain("Mediator.Shaparak.TransferConfirmationSyncAcquirer", DispatcherMessage.MediatorNamespaces);
//        }

//        [Fact]
//        public async Task Mediator_NotValidRequest()
//        {
//            var cardId = "6104337847588405";
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""test"":""" + cardId + @"""}");
//            DispatcherMessage.MediatorNamespaces = new CustomList<string>
//            {
//                "Mediator.Shaparak.AcquirerOrIssuer",
//                "Mediator.Shaparak.CardHolderInquirySyncAcquirer",
//                "Mediator.Shaparak.CardHolderInquirySyncStart",
//                "Mediator.IpgApi.GetCardInformation",
//                "Mediator.Shaparak.CardHolderInquirySyncEnd"
//            };

//            DispatcherMessage.RequestZones = new List<ActiveMqQueueName>
//            {
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz,
//                ActiveMqQueueName.Dmz
//            };

//            DispatcherMessage.SkipProviderErrors = new List<int> { 0, 0, 0, 0, 0 };

//            DispatcherMessage.MediadtorEndPoints = new List<string>
//            {
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000",
//                "http://localhost:12000"
//            };

//            DispatcherMessage.MediatorRegexs = new List<List<MediatorRegexSmallModel>>
//            {
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>(),
//                new List<MediatorRegexSmallModel>()
//            };


//            DispatcherMessage.Irreversibles = new List<int> { 0, 0, 0, 0, 0 };

//            DispatcherMessage.RequestTimeouts = new List<TimeSpan>
//            {
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero,
//                TimeSpan.Zero
//            };

//            await Assert.ThrowsAsync<MediatorException>(async () =>
//            {
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            });
//        }

//    }
//}
