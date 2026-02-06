using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Shaparak.CardHolderAuthenticationEnd
{
    public class FlowTest : MediatorInitializer<Mediator.Shaparak.CardHolderAuthenticationEnd.Mediator>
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
	                                                                    ""MobileNumber"":"""+ mobile + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");


            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("errors:null", response);
            Assert.Contains("status:1", response);
            Assert.Contains($"nationalId:{nid}", response);
            Assert.Contains($"trackingNumber:{tid}", response);
            Assert.Contains($"personalityType:{(int)customerType}", response);
        }

        [Fact]
        public async Task Mediator_ValidRequestForeignLegalCustomer()
        {
            var customerType = CustomerType.ForeignLegalCustomer;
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

            Assert.Contains("errors:null", response);
            Assert.Contains("status:1", response);
            Assert.Contains($"nationalId:{nid}", response);
            Assert.Contains($"trackingNumber:{tid}", response);
            Assert.Contains($"personalityType:null", response);
        }

        [Fact]
        public async Task Mediator_NotMatchMobileWithPersonalityType()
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

            Assert.Contains($"nationalId:{nid}", response);
            Assert.Contains($"trackingNumber:{tid}", response);
            Assert.Contains($"personalityType:{(int)customerType}", response);
            Assert.Contains(@"errorCode:8", response);
            Assert.Contains(@"referenceName:cellphoneNumber", response);
            Assert.Contains(@"status:2", response);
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
