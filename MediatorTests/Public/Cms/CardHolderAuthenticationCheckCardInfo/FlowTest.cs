using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.CardHolderAuthenticationCheckCardInfo
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.CardHolderAuthenticationCheckCardInfo.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequestAllParam()
        {
            var nid = "2300942488";
            var mobile = "09396899594";
            var tid = "1234567897899";
            var rsCode = 1;

            DispatcherMessage.SetExtraValue("NationalCode", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile);
            DispatcherMessage.SetExtraValue("CardInformation", @"{""RsCode"":""" + rsCode + @"""}");
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            DispatcherMessage.MediatorNamespaces = new List<string> { "Mediator.Shaparak.CardHolderAuthenticationStart" };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.IsPreMediationStep);
        }

        [Fact]
        public async Task Mediator_ShaparakFailedResponseCardInformation()
        {
            var nid = "";
            var mobile = "09396899594";
            var tid = "1234567897899";
            var rsCode = 0;

            DispatcherMessage.SetExtraValue("NationalCode", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile);
            DispatcherMessage.SetExtraValue("CardInformation", @"{""RsCode"":""" + rsCode + @"""}");
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");
            DispatcherMessage.MediatorNamespaces = new List<string> { "Mediator.Shaparak.CardHolderAuthenticationStart" };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:6", response);
            Assert.Contains(@"referenceName:sourcePAN", response);
            Assert.Contains($"trackingNumber:{tid}", response);
            Assert.Contains($"personalityType:null", response);
        }

        [Fact]
        public async Task Mediator_EsbFailedResponseCardInformation()
        {
            var nid = "";
            var mobile = "09396899594";
            var tid = "1234567897899";
            var rsCode = 1675;

            DispatcherMessage.SetExtraValue("NationalCode", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile);
            DispatcherMessage.SetExtraValue("CardInformation", @"{""RsCode"":""" + rsCode + @"""}");
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");
            DispatcherMessage.MediatorNamespaces = new List<string>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains($"RsCode:{rsCode}", response);
        }

        [Fact]
        public async Task Mediator_ShaparakMatchMobileRequestEmptyNid()
        {
            var nid = "";
            var mobile = "09396899594";
            var tid = "1234567897899";
            var rsCode = 1;

            DispatcherMessage.SetExtraValue("NationalCode", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile);
            DispatcherMessage.SetExtraValue("CardInformation", @"{""RsCode"":""" + rsCode + @"""}");
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            DispatcherMessage.MediatorNamespaces = new List<string> { "Mediator.Shaparak.CardHolderAuthenticationStart" };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("errors:null", response);
            Assert.Contains("status:1", response);
            Assert.Contains($"nationalId:null", response);
            Assert.Contains($"trackingNumber:{tid}", response);
            Assert.Contains($"personalityType:null", response);
        }

        [Fact]
        public async Task Mediator_ShaparakNotMatchMobileRequestEmptyNid()
        {
            var nid = "";
            var mobile1 = "09396899594";
            var mobile2= "09126899594";
            var tid = "1234567897899";
            var rsCode = 1;

            DispatcherMessage.SetExtraValue("NationalCode", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile1);
            DispatcherMessage.SetExtraValue("CardInformation", @"{""RsCode"":""" + rsCode + @"""}");
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile2 + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            DispatcherMessage.MediatorNamespaces = new List<string> { "Mediator.Shaparak.CardHolderAuthenticationStart" };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:8", response);
            Assert.Contains(@"referenceName:cellphoneNumber", response);
            Assert.Contains($"nationalId:null", response);
            Assert.Contains($"trackingNumber:{tid}", response);
            Assert.Contains($"personalityType:null", response);
        }


        [Fact]
        public async Task Mediator_EsbMatchMobileRequestEmptyNid()
        {
            var nid = "";
            var mobile = "09396899594";
            var tid = "1234567897899";
            var rsCode = 1;

            DispatcherMessage.SetExtraValue("NationalCode", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile);
            DispatcherMessage.SetExtraValue("CardInformation", @"{""RsCode"":""" + rsCode + @"""}");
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
            Assert.Contains($"NationalId:null", response);
            Assert.Contains($"TransactionId:{tid}", response);
            Assert.Contains($"CustomerType:null", response);
        }

        [Fact]
        public async Task Mediator_EsbNotMatchMobileRequestEmptyNid()
        {
            var nid = "";
            var mobile1 = "09396899594";
            var mobile2 = "09126899594";
            var tid = "1234567897899";
            var rsCode = 1;

            DispatcherMessage.SetExtraValue("NationalCode", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile1);
            DispatcherMessage.SetExtraValue("CardInformation", @"{""RsCode"":""" + rsCode + @"""}");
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
            Assert.Contains($"NationalId:null", response);
            Assert.Contains($"TransactionId:{tid}", response);
            Assert.Contains($"CustomerType:null", response);
        }

        [Fact]
        public async Task Mediator_ExceptionHandler()
        {
            var nid = "";
            var mobile1 = "09396899594";
            var mobile2 = "09126899594";
            var tid = "1234567897899";
            var rsCode = 0;

            DispatcherMessage.SetExtraValue("NationalCode", nid);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile1);
            DispatcherMessage.SetExtraValue("CardInformation", @"{""RsCode"":""" + rsCode + @"""}");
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
