using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.TopUp.PSP.ShopChargePurchase

{
    public class FlowTest : MediatorInitializer<Mediator.Psp.ShopChargePurchase.Mediator>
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
                                                    ""username"":""test"",
                                                    ""roles"":[{
                                                                    ""authority"":""ROLE_admin""}]
                                                    }";
            await TokenMediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(!string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("ShopServiceToken")));
        }

        [Fact]
        public async Task GetToken_inRedisDb_Success()
        {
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
                        ""TransactionId"": ""C5163-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3499"",
                        ""InvoiceId"" :""1"",
                        ""DestMobileNumber"": ""09391111130"",
                        ""SourceMobileNumber"": ""019204422335"",
                        ""ProductCode"": ""3"",
                        ""Username"": ""test"",
                        ""Amount"": ""20000"",
                        ""CardNumber"": ""6104335525659865"",
                        ""ReferenceNumber"": ""1255893"",
                        ""TraceNumber"": ""123456"",
                        ""TransactionDate"": ""{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}"",
                        ""Sign"":""rt"",
                        ""Merchant"":
                        {{
                            ""MerchantCode"": ""211052"",
                            ""CategoryCode"": ""null"",
                            ""TerminalType"": ""2"",
                            ""TerminalTypeName"": ""ﺱﺎﻠﻧی"",
                            ""TerminalCode"": ""386390"",
                            ""Ip"": ""109.162.138.74""
                        }},
                            ""OtherParams"":{{ ""NationalCode"": ""0015222220""}}
                        }}");
            DispatcherMessage.SetExtraValue("ShopServiceToken", "bearer eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJwYXNoYSIsInNjb3BlcyI6IlJPTEVfYWRt aW4iLCJpYXQiOjE1NjQyOTU4MDUsImV4cCI6MTU2NDMxMzgwNX0._PZDfa2b0URbmAwm0IZoAEh9aR4SkY14Y6z2ZzynIwM");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                                    ""invoiceId"": ""1"",
                                    ""responseCode"": ""0"",
                                    ""responseMessage"": ""Success"",
                                    ""transactionId"": """",
                                    ""otherParams"": """"
                                    }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyTransactionId_throwException()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                        ""TransactionId"": """",
                        ""invoiceId"" :""1"",
                        ""DestMobileNumber"": ""09391111130"",
                        ""SourceMobileNumber"": ""019204422335"",
                        ""ProductCode"": ""3"",
                        ""Username"": ""test"",
                        ""Amount"": ""20000"",
                        ""CardNumber"": ""6104335525659865"",
                        ""ReferenceNumber"": ""1255893"",
                        ""TraceNumber"": ""123456"",
                        ""TransactionDate"": ""2021-01-26 13:15:10"",
                        ""Merchant"":
                        {
                            ""MerchantCode"": ""211052"",
                            ""CategoryCode"": ""null"",
                            ""TerminalType"": ""2"",
                            ""TerminalTypeName"": ""ﺱﺎﻠﻧی"",
                            ""TerminalCode"": ""386390"",
                            ""Ip"": ""109.162.138.74""
                        },
                            ""OtherParams"":{ ""nationalCode"": ""0015222220""}
                        }");
            DispatcherMessage.SetExtraValue("ShopServiceToken", "bearer eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJwYXNoYSIsInNjb3BlcyI6IlJPTEVfYWRt aW4iLCJpYXQiOjE1NjQyOTU4MDUsImV4cCI6MTU2NDMxMzgwNX0._PZDfa2b0URbmAwm0IZoAEh9aR4SkY14Y6z2ZzynIwM");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        
        [Fact]
        public async Task Mediator_InvalidTransactionDate_throwsException()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                        ""TransactionId"": ""C5163-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3499"",
                        ""invoiceId"" :""1"",
                        ""DestMobileNumber"": ""09391111130"",
                        ""SourceMobileNumber"": ""019204422335"",
                        ""ProductCode"": ""3"",
                        ""Username"": ""test"",
                        ""Amount"": ""20000"",
                        ""CardNumber"": ""6104335525659865"",
                        ""ReferenceNumber"": ""1255893"",
                        ""TraceNumber"": ""123456"",
                        ""TransactionDate"": ""1399/09/09"",
                        ""Merchant"":
                        {
                            ""MerchantCode"": ""211052"",
                            ""CategoryCode"": ""null"",
                            ""TerminalType"": ""2"",
                            ""TerminalTypeName"": ""ﺱﺎﻠﻧی"",
                            ""TerminalCode"": ""386390"",
                            ""Ip"": ""109.162.138.74""
                        },
                            ""OtherParams"":{ ""nationalCode"": ""00152222200""}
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
                        ""TransactionId"": ""C5163-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3499"",
                        ""InvoiceId"" :""1"",
                        ""DestMobileNumber"": ""09391111130"",
                        ""SourceMobileNumber"": ""019204422335"",
                        ""ProductCode"": ""3"",
                        ""Username"": ""test"",
                        ""Amount"": ""20000"",
                        ""CardNumber"": ""6104335525659865"",
                        ""ReferenceNumber"": ""1255893"",
                        ""TraceNumber"": ""123456"",
                        ""TransactionDate"": ""{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}"",
                        ""Sign"":""rt"",
                        ""Merchant"":
                        {{
                            ""MerchantCode"": ""211052"",
                            ""CategoryCode"": ""null"",
                            ""TerminalType"": ""3"",
                            ""TerminalTypeName"": ""ﺱﺎﻠﻧی"",
                            ""TerminalCode"": ""386390"",
                            ""Ip"": ""109.162.138.74""
                        }},
                            ""OtherParams"":{{ ""NationalCode"": ""0015222220""}}
                        }}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = @"{""timestamp"":""2021-01-26T14:48:31.284+00:00"",""status"":400,""error"":""Bad Request"",""message"":"""",""path"":""/shop-inquiry""}";
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_RepititiveInvoiceId()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                        ""TransactionId"": ""C5163-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3499"",
                        ""InvoiceId"" :""1"",
                        ""DestMobileNumber"": ""09391111130"",
                        ""SourceMobileNumber"": ""019204422335"",
                        ""ProductCode"": ""3"",
                        ""Username"": ""test"",
                        ""Amount"": ""20000"",
                        ""CardNumber"": ""6104335525659865"",
                        ""ReferenceNumber"": ""1255893"",
                        ""TraceNumber"": ""123456"",
                        ""TransactionDate"": ""{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}"",
                        ""Sign"":""rt"",
                        ""Merchant"":
                        {{
                            ""MerchantCode"": ""211052"",
                            ""CategoryCode"": ""null"",
                            ""TerminalType"": ""3"",
                            ""TerminalTypeName"": ""ﺱﺎﻠﻧی"",
                            ""TerminalCode"": ""386390"",
                            ""Ip"": ""109.162.138.74""
                        }},
                            ""OtherParams"":{{ ""NationalCode"": ""0015222220""}}
                        }}");
            DispatcherMessage.SetExtraValue("ShopServiceToken", "bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                                ""invoiceId"":""5454785152530"",
                                ""responseCode"":""41600"",
                                ""responseMessage"":""invoice number has been reserved"",
                                ""transactionId"":null,
                                ""otherParams"":null}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :2161", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
