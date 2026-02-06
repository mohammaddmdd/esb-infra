using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Shaparak.TransferConfirmationSyncAcquirer
{
    public class FlowTest : MediatorInitializer<Mediator.Shaparak.TransferConfirmationSyncAcquirer.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequestDirect()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""ShaparakTID"":""E63bf84dc34784297b0aa3404e788d176"",
                ""TransactionDate"":""1348/11/07 22:11:07.465"",               
                ""Amount"": 10000
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                                    ""trackingNumber"": ""1000-C7dea31b314f64f1d94a9469d1a57b636-683"",
                                                    ""transactionId"": ""dfg5645trdghui56-dfg"",                                                                                           
                                                    ""amount"": 10000.0,
                                                    ""status"": 1,
                                                    ""errors"": [],
                                                    ""securityFactor"": ""bRYuwenvDemYW7OWDoQ4vGNKJ0/rNXDP5zumrWhSurdTneAqV0nvjs59J/0F0V1F+7Ki4OdPQ5ZpuInlsf+Z+6ea7zofN4ybECF99FMhINyIxNGNiWkdeHNitRr80qaFx5Uri8cmPIrAmgJaMXmkuSqg6pGr/qrnInKXRij2FYY=""
                                                }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidRequestNoDirect()
        {
            var req = @"{
                ""ShaparakTID"":""E63bf84dc34784297b0aa3404e788d176"",
                ""RegistrationDate"":""5054169500000010"",               
                ""Amount"": 10000
                }";

            DispatcherMessage.SetExtraValue("TransferConfirmationSyncModel", req);
            DispatcherMessage.SetExtraValue("AutoVerify", true);

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                                    ""trackingNumber"": ""1000-C7dea31b314f64f1d94a9469d1a57b636-683"",
                                                    ""transactionId"": ""dfg5645trdghui56-dfg"",                                                                                           
                                                    ""amount"": 10000.0,
                                                    ""status"": 1,
                                                    ""errors"": [],
                                                    ""securityFactor"": ""bRYuwenvDemYW7OWDoQ4vGNKJ0/rNXDP5zumrWhSurdTneAqV0nvjs59J/0F0V1F+7Ki4OdPQ5ZpuInlsf+Z+6ea7zofN4ybECF99FMhINyIxNGNiWkdeHNitRr80qaFx5Uri8cmPIrAmgJaMXmkuSqg6pGr/qrnInKXRij2FYY=""
                                                }";
            DispatcherMessage.SetExtraValue("CardTransferSyncAcquirerResult", "RsCode:1");
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode:1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_BadRequestNullShaparakTID()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{                
                ""TransactionDate"":""5054169500000010"",               
                ""Amount"": 10000
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestShaparakTID()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""ShaparakTID"":""123"",
                ""TransactionDate"":""5054169500000010"",               
                ""Amount"": 10000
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
                ""ShaparakTID"":""E63bf84dc34784297b0aa3404e788d176"",                             
                ""Amount"": 10000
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
                ""ShaparakTID"":""E63bf84dc34784297b0aa3404e788d176"",
                ""TransactionDate"":""aa"",               
                ""Amount"": 10000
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
                ""ShaparakTID"":""E63bf84dc34784297b0aa3404e788d176"",
                ""TransactionDate"":""5054169500000010""                
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_HubFailedResponseDirect1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""ShaparakTID"":""E63bf84dc34784297b0aa3404e788d176"",
                ""TransactionDate"":""1348/11/07 22:11:07.465"",               
                ""Amount"": 10000
                }");

            DispatcherMessage.SetExtraValue("AutoVerify", false);

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                                    ""trackingNumber"": ""1000-C7dea31b314f64f1d94a9469d1a57b636-683"",
                                                    ""transactionId"": ""dfg5645trdghui56-dfg"",                                                                                           
                                                    ""amount"": 10000.0,
                                                    ""status"": 2,
                                                    ""errors"": [{errorCode:14}],
                                                    ""securityFactor"": ""bRYuwenvDemYW7OWDoQ4vGNKJ0/rNXDP5zumrWhSurdTneAqV0nvjs59J/0F0V1F+7Ki4OdPQ5ZpuInlsf+Z+6ea7zofN4ybECF99FMhINyIxNGNiWkdeHNitRr80qaFx5Uri8cmPIrAmgJaMXmkuSqg6pGr/qrnInKXRij2FYY=""
                                                }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1060", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_HubFailedResponseDirect2()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""ShaparakTID"":""E63bf84dc34784297b0aa3404e788d176"",
                ""TransactionDate"":""1348/11/07 22:11:07.465"",               
                ""Amount"": 10000
                }");
            DispatcherMessage.SetExtraValue("AutoVerify", false);

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{                                                    
                                                    ""status"": 3,
                                                    ""errors"": [],
                                                    ""securityFactor"": ""bRYuwenvDemYW7OWDoQ4vGNKJ0/rNXDP5zumrWhSurdTneAqV0nvjs59J/0F0V1F+7Ki4OdPQ5ZpuInlsf+Z+6ea7zofN4ybECF99FMhINyIxNGNiWkdeHNitRr80qaFx5Uri8cmPIrAmgJaMXmkuSqg6pGr/qrnInKXRij2FYY=""
                                                }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1108", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_HubFailedResponseNoDirect1()
        {
            var req = @"{
                ""ShaparakTID"":""E63bf84dc34784297b0aa3404e788d176"",
                ""RegistrationDate"":""5054169500000010"",               
                ""Amount"": 10000
                }";

            DispatcherMessage.SetExtraValue("TransferConfirmationSyncModel", req);
            DispatcherMessage.SetExtraValue("AutoVerify", true);

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                                    ""trackingNumber"": ""1000-C7dea31b314f64f1d94a9469d1a57b636-683"",
                                                    ""transactionId"": ""dfg5645trdghui56-dfg"",                                                                                           
                                                    ""amount"": 10000.0,
                                                    ""status"": 2,
                                                    ""errors"": [{errorCode:14}],
                                                    ""securityFactor"": ""bRYuwenvDemYW7OWDoQ4vGNKJ0/rNXDP5zumrWhSurdTneAqV0nvjs59J/0F0V1F+7Ki4OdPQ5ZpuInlsf+Z+6ea7zofN4ybECF99FMhINyIxNGNiWkdeHNitRr80qaFx5Uri8cmPIrAmgJaMXmkuSqg6pGr/qrnInKXRij2FYY=""
                                                }";

            DispatcherMessage.SetExtraValue("CardTransferSyncAcquirerResult", "RsCode:1");

            DispatcherMessage.Transactions.Add(new Transaction<TransferCardTransaction>("", 0, new TransferCardTransaction(), TransactionKind.PayOrder));
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1060", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_HubFailedResponseNoDirect2()
        {
            var req = @"{
                ""ShaparakTID"":""E63bf84dc34784297b0aa3404e788d176"",
                ""RegistrationDate"":""5054169500000010"",               
                ""Amount"": 10000
                }";

            DispatcherMessage.SetExtraValue("TransferConfirmationSyncModel", req);
            DispatcherMessage.SetExtraValue("AutoVerify", true);

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{                                                    
                                                    ""status"": 3,
                                                    ""errors"": [],
                                                    ""securityFactor"": ""bRYuwenvDemYW7OWDoQ4vGNKJ0/rNXDP5zumrWhSurdTneAqV0nvjs59J/0F0V1F+7Ki4OdPQ5ZpuInlsf+Z+6ea7zofN4ybECF99FMhINyIxNGNiWkdeHNitRr80qaFx5Uri8cmPIrAmgJaMXmkuSqg6pGr/qrnInKXRij2FYY=""
                                                }";

            DispatcherMessage.SetExtraValue("CardTransferSyncAcquirerResult", "RsCode:1");
            DispatcherMessage.Transactions.Add(new Transaction<TransferCardTransaction>("", 0, new TransferCardTransaction(), TransactionKind.PayOrder));
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1108", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
