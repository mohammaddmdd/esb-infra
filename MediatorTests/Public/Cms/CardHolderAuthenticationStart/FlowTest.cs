using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.CardHolderAuthenticationStart
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.CardHolderAuthenticationStart.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequest()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""TransactionId"":""1234567897899"",
	                                                                    ""MobileNumber"":""09396899594"",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.GetExtraValue<string>("CardHolderAuthReq");

            Assert.NotNull(response);
        }

        [Fact]
        public async Task Mediator_BadRequest_EmptyParamTransactionId()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""TransactionId"":"""",
	                                                                    ""MobileNumber"":""09396899594"",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1194", response);
        }

        [Fact]
        public async Task Mediator_BadRequest_EmptyParamMobileNumber()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""TransactionId"":""1234567897899"",
	                                                                    ""MobileNumber"":"""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1194", response);
        }

        [Fact]
        public async Task Mediator_BadRequest_EmptyParamCardNumber()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""TransactionId"":""1234567897899"",
	                                                                    ""MobileNumber"":""09396899594"",
	                                                                    ""CardNumber"":""""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1194", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_WrongParamTransactionId()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""TransactionId"":""123456"",
	                                                                    ""MobileNumber"":""09396899594"",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1038", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_WrongParamMobileNumber()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""TransactionId"":""1234567897899"",
	                                                                    ""MobileNumber"":""396899594"",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1038", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_WrongParamCardNumber()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""TransactionId"":""1234567897899"",
	                                                                    ""MobileNumber"":""09396899594"",
	                                                                    ""CardNumber"":""50222910081""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1038", response);
        }
    }
}
