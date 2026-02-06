using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.TopUp.PSP.InquiryShopCharge

{
    public class FlowTest : MediatorInitializer<Mediator.Psp.InquiryShopCharge.Mediator>
    {
        public Mediator.Psp.ShopGetToken.Mediator TokenMediator =>
    (Mediator.Psp.ShopGetToken.Mediator)Activator.CreateInstance(typeof(Mediator.Psp.ShopGetToken.Mediator));


        [Fact]
        public async Task GetToken_new_Success()
        {
            await TokenMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                                                    ""token"":
                                                    ""eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJwYXNoYSIsInNjb3BlcyI6IlJPTEVfYWRt aW4iLCJpYXQiOjE1NjQyOTU4MDUsImV4cCI6MTU2NDMxMzgwNX0._PZDfa2b0URbmAwm0IZoAEh9aR4SkY14Y6z2ZzynIwM"",
                                                    ""username"":""testATM"",
                                                    ""roles"":[{
                                                                    ""authority"":""ROLE_admin""}]
                                                    }";
            await TokenMediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(!string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("ShopServiceToken")));
        }

        [Fact]
        public async Task GetToken_inRedisDb_Success()
        {
            //needs to be filled in advance
            await TokenMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(!string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("ShopServiceToken")));
        }

        [Fact]
        public async Task GetToken_new_Failed()
        {
            await TokenMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = @"internal error, please try again";
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                             ""InvoiceId"": ""91198"",
                                                             ""OperatorId"": ""1"",
                                                             ""TransactionDate"": ""{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}""
                                                              }}");
            DispatcherMessage.SetExtraValue("ShopServiceToken", "bearer eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJwYXNoYSIsInNjb3BlcyI6IlJPTEVfYWRt aW4iLCJpYXQiOjE1NjQyOTU4MDUsImV4cCI6MTU2NDMxMzgwNX0._PZDfa2b0URbmAwm0IZoAEh9aR4SkY14Y6z2ZzynIwM");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                                    ""resultCode"": ""0"",
                                    ""resultMsg"": ""Success"",
                                    ""invoiceId"": ""91198"",
                                    ""operatorResponseCode"": null,
                                    ""operatorResponseMsg"": null
                                    }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyInvoiceId_throwException()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                        ""InvoiceId"": "",
                                                        ""OperatorId"": ""1"",
                                                        ""TransactionDate"": ""{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}""
                                                         }}");
            DispatcherMessage.SetExtraValue("ShopServiceToken", "bearer eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJwYXNoYSIsInNjb3BlcyI6IlJPTEVfYWRt aW4iLCJpYXQiOjE1NjQyOTU4MDUsImV4cCI6MTU2NDMxMzgwNX0._PZDfa2b0URbmAwm0IZoAEh9aR4SkY14Y6z2ZzynIwM");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_InvalidTransactionDate_throwException()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                        ""InvoiceId"": ""123456"",
                                                        ""OperatorId"": ""1"",
                                                        ""TransactionDate"": ""2021-01-26 08:40:19""
                                                         }");
            DispatcherMessage.SetExtraValue("ShopServiceToken", "bearer eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJwYXNoYSIsInNjb3BlcyI6IlJPTEVfYWRt aW4iLCJpYXQiOjE1NjQyOTU4MDUsImV4cCI6MTU2NDMxMzgwNX0._PZDfa2b0URbmAwm0IZoAEh9aR4SkY14Y6z2ZzynIwM");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_TokenHasNotBeenAdded()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{ 
                                                ""InvoiceId"": ""5454785152530"",
                                                ""OperatorId"": ""1"",
                                                ""TransactionDate"": ""{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}""}}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = @"{""timestamp"":""2021-01-26T14:48:31.284+00:00"",""status"":400,""error"":""Bad Request"",""message"":"""",""path"":""/shop-inquiry""}";
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_InvalidInvoiceId()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{ 
                                                ""InvoiceId"": ""5454785152530"",
                                                ""OperatorId"": ""1"",
                                                ""TransactionDate"": ""{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}""}}");
            DispatcherMessage.SetExtraValue("ShopServiceToken", "bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
                    {
                        ""resultCode"":65000,
                        ""resultMsg"":""تراکنشی با شماره فاکتور داده شده پیدا نشد."",
                        ""invoiceId"":""5454785152530"",
                        ""operatorResponseCode"":null,
                        ""operatorResponseMsg"":null
                    }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
