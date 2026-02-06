using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Shaparak.CardTransferSyncStart
{
    public class FlowTest : MediatorInitializer<Mediator.Shaparak.CardTransferSyncStart.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequest()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000, 
                ""Pin"": ""51214"", 
                ""Cvv2"": ""197"", 
                ""ExpierDate"": ""0005"", 
                ""SecurityControl"": 0, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""ApprovalCode"": ""01213833"", 
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5,
                ""AutoVerify"":false,
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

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
        public async Task Mediator_BadRequestNullPin()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000,                 
                ""Cvv2"": ""197"", 
                ""ExpierDate"": ""0005"", 
                ""SecurityControl"": 0, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""ApprovalCode"": ""01213833"", 
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5,
                ""AutoVerify"":false,
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestPin()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000, 
                ""Pin"": ""1"", 
                ""Cvv2"": ""197"", 
                ""ExpierDate"": ""0005"", 
                ""SecurityControl"": 0, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""ApprovalCode"": ""01213833"", 
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5,
                ""AutoVerify"":false,
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestNullCvv2()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000, 
                ""Pin"": ""51214"",                 
                ""ExpierDate"": ""0005"", 
                ""SecurityControl"": 0, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""ApprovalCode"": ""01213833"", 
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5,
                ""AutoVerify"":false,
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestCvv2()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000, 
                ""Pin"": ""51214"", 
                ""Cvv2"": ""1"", 
                ""ExpierDate"": ""0005"", 
                ""SecurityControl"": 0, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""ApprovalCode"": ""01213833"", 
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5,
                ""AutoVerify"":false,
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestNullExpierDate()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000, 
                ""Pin"": ""51214"", 
                ""Cvv2"": ""197"",                 
                ""SecurityControl"": 0, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""ApprovalCode"": ""01213833"", 
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5,
                ""AutoVerify"":false,
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestExpierDate()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000, 
                ""Pin"": ""51214"", 
                ""Cvv2"": ""197"", 
                ""ExpierDate"": ""00"", 
                ""SecurityControl"": 0, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""ApprovalCode"": ""01213833"", 
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5,
                ""AutoVerify"":false,
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestSecurityControl()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""SourcePAN"":""5054169500000010"",
                ""DestinationPAN"":""5054169500000119"",
                ""Amount"": 10000, 
                ""Pin"": ""51214"", 
                ""Cvv2"": ""197"", 
                ""ExpierDate"": ""0005"", 
                ""SecurityControl"": 100000, 
                ""SpecialNumber"":""321FDDFS4564565"",
                ""ApprovalCode"": ""01213833"", 
                ""SourceAddress"":""192.168.0.1"",
                ""Localization"":0,
                ""AcceptorCode"":""000000000000003"",
                ""TerminalNumber"":""00000115"",
                ""TerminalType"":5,
                ""AutoVerify"":false,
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
