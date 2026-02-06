using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.CardHolderAuthenticationEnd
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.CardHolderAuthenticationEnd.Mediator>
    {
        public enum CustomerType
        {
            RealCustomer, LegalCustomer, ForeignRealCustomer, ForeignLegalCustomer
        }

        [Fact]
        public async Task Mediator_ValidRequestAllParam()
        {
            var customerType = CustomerType.RealCustomer;
            var nid = "2300942488";
            var mobile = "09396899594";
            var tid = "1234567897899";
            DispatcherMessage.SetExtraValue("NationalId", nid);
            DispatcherMessage.SetExtraValue("CustomerType", customerType.ToString());
            DispatcherMessage.SetExtraValue("MobileNumber", mobile);
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");


            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("IsSuccess:true", response);
            Assert.Contains("RsCode:1", response);
            Assert.Contains($"NationalId:{nid}", response);
            Assert.Contains($"TransactionId:{tid}", response);
            Assert.Contains($"CustomerType:{(int)customerType}", response);
        }

    
        [Fact]
        public async Task Mediator_NotMatchMobile()
        {
            var customerType = CustomerType.RealCustomer;
            var nid = "2300942488";
            var mobile1 = "09396899594";
            var mobile2 = "09126899594";
            var tid = "1234567897899";
            DispatcherMessage.SetExtraValue("NationalId", nid);
            DispatcherMessage.SetExtraValue("CustomerType", customerType.ToString());
            DispatcherMessage.SetExtraValue("MobileNumber", mobile1);
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile2 + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("IsSuccess:false", response);
            Assert.Contains("RsCode:1736", response);
            Assert.Contains($"NationalId:{nid}", response);
            Assert.Contains($"TransactionId:{tid}", response);
            Assert.Contains($"CustomerType:{(int)customerType}", response);
        }


        [Fact]
        public async Task Mediator_ExceptionHandler()
        {
            var customerType = CustomerType.ForeignLegalCustomer;
            var nid = "2300942488";
            var mobile = "09396899594";
            var tid = "1234567897899";
            DispatcherMessage.SetExtraValue("NationalId", nid);
            DispatcherMessage.SetExtraValue("CustomerType", customerType);
            DispatcherMessage.SetExtraValue("MobileNumber", mobile);
            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }
    }
}
