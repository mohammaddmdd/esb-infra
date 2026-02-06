using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Shaparak.TransferConfirmationAsyncAcquirer
{
    public class FlowTest : MediatorInitializer<Mediator.Shaparak.TransferConfirmationAsyncAcquirer.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequest()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"":""C5163-E1839fa06991b4e7f9f978a4b28d4a421-2508"",
                ""ShaparakTID"":""E63bf84dc34784297b0aa3404e788d176"",
                ""RegistrationDate"":""1399/11/07 22:11:07.465"",               
                ""Amount"": 10000
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_BadRequestNullTransactionId()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{   
                ""ShaparakTID"":""E63bf84dc34784297b0aa3404e788d176"",
                ""RegistrationDate"":""1348/11/07 22:11:07.465"",              
                ""Amount"": 10000
                }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }


        [Fact]
        public async Task Mediator_BadRequestNullShaparakTID()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{    
                ""TransactionId"":""C5163-E1839fa06991b4e7f9f978a4b28d4a421-2508"",
                ""RegistrationDate"":""1348/11/07 22:11:07.465"",              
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
    }
}
