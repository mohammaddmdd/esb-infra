using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Shaparak.CardHolderInquirySyncStart
{
    public class FlowTest : MediatorInitializer<Mediator.Shaparak.CardHolderInquirySyncStart.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequest()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                                    ""trackingNumber"": ""1000-C7dea31b314f64f1d94a9469d1a57b636-683"",
                                                    ""transactionId"": ""dfg5645trdghui56-dfg"",
                                                    ""registrationDate"": 2314567465,
                                                    ""transactionDate"": 453454354,
                                                    ""stan"": 12345678910,
                                                    ""rrn"": ""1234567890"",
                                                    ""additionalResponseData"": ""Happy Birthday!"",
                                                    ""cardHolderName"": ""Card Holder Name"",
                                                    ""approvalCode"": ""6789797979"",
                                                    ""amount"": 10000.0,
                                                    ""status"": 1,
                                                    ""errors"": [],
                                                    ""securityFactor"": ""bRYuwenvDemYW7OWDoQ4vGNKJ0/rNXDP5zumrWhSurdTneAqV0nvjs59J/0F0V1F+7Ki4OdPQ5ZpuInlsf+Z+6ea7zofN4ybECF99FMhINyIxNGNiWkdeHNitRr80qaFx5Uri8cmPIrAmgJaMXmkuSqg6pGr/qrnInKXRij2FYY=""
                                                }";

            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.True(!string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<long>("IssuerAmount").ToString()));
            Assert.True(!string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("IssuerTransactionId")));
        }

        [Fact]
        public async Task Mediator_BadRequestNullTrxId()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":"""",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestTrxId()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestSourcePAN()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""123"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestNullSourcePAN()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":"""",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestDestinationPAN()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""123"",
                ""Amount"": 10000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestNullDestinationPAN()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":"""",
                ""Amount"": 10000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestNullAmount()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",                
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestAmount()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 0, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestSpecialNumber()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 0, 
                ""SpecialNumber"":""321FDDasdasdasdasdasdasdasd1231231231231231231231231231231231231231234234234234234234FS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestSourceAddress()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 1000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestNullSourceAddress()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 1000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":"""",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestLocalization()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 1000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":4,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestNullLocalization()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 1000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",                
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestAcceptorCode()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 0, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestNullAcceptorCode()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 0, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,                
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestTerminalNumber()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 0, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":1000,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00115"",
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestNullTerminalNumber()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 0, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":1000,
                ""AcceptorCode"":""000000000000003"",                
                ""TerminalType"":5
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestTerminalType()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 1000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":35
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestNullTerminalType()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 1000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115""                
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
