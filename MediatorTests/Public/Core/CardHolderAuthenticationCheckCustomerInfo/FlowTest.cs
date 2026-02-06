using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.CardHolderAuthenticationCheckCustomerInfo
{
    public class FlowTest : MediatorInitializer<Mediator.Core.CardHolderAuthenticationCheckCustomerInfo.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequestAllParam()
        {
            var nid = "2300942488";
            var mobile = "09396899594";
            var tid = "1234567897899";
            var rsCode = 1;
            var customerNumber = "1003";

            DispatcherMessage.SetExtraValue("NationalId", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile);
            DispatcherMessage.SetExtraValue("CustomerNumber", customerNumber);
            DispatcherMessage.SetExtraValue("CustomerInformation", @"{""RsCode"":""" + rsCode + @"""}");
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");
            
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.IsPreMediationStep);
        }

        [Fact]
        public async Task Mediator_ShaparakFailedResponseMatchMobile()
        {
            var nid = "2300942488";
            var mobile = "09396899594";
            var tid = "1234567897899";
            var rsCode = 0;
            var customerNumber = "";

            DispatcherMessage.SetExtraValue("NationalId", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile);
            DispatcherMessage.SetExtraValue("CustomerNumber", customerNumber);
            DispatcherMessage.SetExtraValue("CustomerInformation", @"{""RsCode"":""" + rsCode + @"""}");
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");
            DispatcherMessage.MediatorNamespaces=new List<string>{ "Mediator.Shaparak.CardHolderAuthenticationStart" };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("errors:null", response);
            Assert.Contains("status:1", response);
            Assert.Contains($"nationalId:{nid}", response);
            Assert.Contains($"trackingNumber:{tid}", response);
            Assert.Contains($"personalityType:null", response);
        }

        [Fact]
        public async Task Mediator_ShaparakFailedResponseNotMatchMobile()
        {
            var nid = "2300942488";
            var mobile1 = "09396899594";
            var mobile2 = "09126899594";
            var tid = "1234567897899";
            var rsCode = 0;
            var customerNumber = "";

            DispatcherMessage.SetExtraValue("NationalId", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile1);
            DispatcherMessage.SetExtraValue("CustomerNumber", customerNumber);
            DispatcherMessage.SetExtraValue("CustomerInformation", @"{""RsCode"":""" + rsCode + @"""}");
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile2 + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");
            DispatcherMessage.MediatorNamespaces = new List<string> { "Mediator.Shaparak.CardHolderAuthenticationStart" };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains($"nationalId:{nid}", response);
            Assert.Contains($"trackingNumber:{tid}", response);
            Assert.Contains($"personalityType:null", response);
            Assert.Contains(@"errorCode:8", response);
            Assert.Contains(@"referenceName:cellphoneNumber", response);
            Assert.Contains(@"status:2", response);
        }

        [Fact]
        public async Task Mediator_EsbFailedResponseMatchMobile()
        {
            var nid = "2300942488";
            var mobile = "09396899594";
            var tid = "1234567897899";
            var rsCode = 0;
            var customerNumber = "";

            DispatcherMessage.SetExtraValue("NationalId", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile);
            DispatcherMessage.SetExtraValue("CustomerNumber", customerNumber);
            DispatcherMessage.SetExtraValue("CustomerInformation", @"{""RsCode"":""" + rsCode + @"""}");
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            DispatcherMessage.MediatorNamespaces = new List<string>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("IsSuccess:true", response);
            Assert.Contains("RsCode:1", response);
            Assert.Contains($"NationalId:{nid}", response);
            Assert.Contains($"TransactionId:{tid}", response);
            Assert.Contains($"CustomerType:null", response);
        }

        [Fact]
        public async Task Mediator_EsbFailedResponseNotMatchMobile()
        {
            var nid = "2300942488";
            var mobile1 = "09396899594";
            var mobile2 = "09126899594";
            var tid = "1234567897899";
            var rsCode = 0;
            var customerNumber = "";

            DispatcherMessage.SetExtraValue("NationalId", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile1);
            DispatcherMessage.SetExtraValue("CustomerNumber", customerNumber);
            DispatcherMessage.SetExtraValue("CustomerInformation", @"{""RsCode"":""" + rsCode + @"""}");
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile2 + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            DispatcherMessage.MediatorNamespaces = new List<string>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("IsSuccess:false", response);
            Assert.Contains("RsCode:1736", response);
            Assert.Contains($"NationalId:{nid}", response);
            Assert.Contains($"TransactionId:{tid}", response);
            Assert.Contains($"CustomerType:null", response);
        }

        [Fact]
        public async Task Mediator_ExceptionHandler()
        {
            var nid = "2300942488";
            var mobile1 = "09396899594";
            var mobile2 = "09126899594";
            var tid = "1234567897899";
            var rsCode = 0;
            var customerNumber = "";

            DispatcherMessage.SetExtraValue("NationalId", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile1);
            DispatcherMessage.SetExtraValue("CustomerNumber", customerNumber);
            DispatcherMessage.SetExtraValue("CustomerInformation", @"{""RsCode"":""" + rsCode + @"""}");
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile2 + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }
    }
}
