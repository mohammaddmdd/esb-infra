using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Shaparak.TransactionInquirySyncAcquirer
{
    public class FlowTest : MediatorInitializer<Mediator.Shaparak.TransactionInquirySyncAcquirer.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequest()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""ShaparakTID"":""5054169500000010"",
                ""RegistrationDate"":""1398/11/07 22:11:07.465"",
                ""Amount"":1000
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
                                                    ""transactionType"": 1,
                                                    ""additionalResponseData"": ""Happy Birthday!"",                                                   
                                                    ""amount"": 10000.0,
                                                    ""status"": 1,
                                                    ""errors"": [],
                                                    ""securityFactor"": ""bRYuwenvDemYW7OWDoQ4vGNKJ0/rNXDP5zumrWhSurdTneAqV0nvjs59J/0F0V1F+7Ki4OdPQ5ZpuInlsf+Z+6ea7zofN4ybECF99FMhINyIxNGNiWkdeHNitRr80qaFx5Uri8cmPIrAmgJaMXmkuSqg6pGr/qrnInKXRij2FYY=""
                                                }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_BadRequestNullTrxId()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{               
                ""ShaparakTID"":""5054169500000010"",
                ""TransactionDate"":""1398/11/07 22:11:07.465"",
                ""Amount"":1000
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
                ""TransactionId"":""E63bf84dc34784297b0aa3404e788d176-2452"",
                ""ShaparakTID"":""5054169500000010"",
                ""TransactionDate"":""1398/11/07 22:11:07.465"",
                ""Amount"":1000
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestNullTId()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",               
                ""TransactionDate"":""1398/11/07 22:11:07.465"",
                ""Amount"":1000
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestTId()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""ShaparakTID"":""123"",
                ""TransactionDate"":""1398/11/07 22:11:07.465"",
                ""Amount"":1000
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestNullTransactionDate()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""ShaparakTID"":""5054169500000010"",             
                ""Amount"":1000
                }");


            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestTransactionDate()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""ShaparakTID"":""5054169500000010"",
                ""TransactionDate"":""1398/11"",
                ""Amount"":1000
                }");


            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_NotValidHubResponse01()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""ShaparakTID"":""5054169500000010"",
                ""RegistrationDate"":""1398/11/07 22:11:07.465"",
                ""Amount"":1000
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{                                                    
                                                    ""status"": 3,
                                                    ""errors"": [{errorCode:14}]                                                  
                                                }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1108", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_NotValidHubResponse02()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E63bf84dc34784297b0aa3404e788d176-2452"",
                ""ShaparakTID"":""5054169500000010"",
                ""RegistrationDate"":""1398/11/07 22:11:07.465"",
                ""Amount"":1000
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{                                                    
                                                    ""status"": 2,
                                                    ""errors"": [{errorCode:14}]                                                  
                                                }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1060", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
