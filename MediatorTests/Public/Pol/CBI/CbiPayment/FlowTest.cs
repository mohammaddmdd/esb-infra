using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pol.CBI.CbiPayment
{
    public class FlowTest : MediatorInitializer<Mediator.Pol.CbiPayment.Mediator>
    {
        public Mediator.Pol.CbiGetToken.Mediator TokenMediator =>
            (Mediator.Pol.CbiGetToken.Mediator)Activator.CreateInstance(typeof(Mediator.Pol.CbiGetToken.Mediator));

        [Fact]
        public async Task Mediator_validData_success_WithTokenInExtraValue()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.SetExtraValue("PaymentXmlRequest", "xmlDocument");
            DispatcherMessage.RequestHeaders.Add("x-message-type", new[] { "pacs.008" });
            DispatcherMessage.SetExtraValue("PolToken", "Bearer tetet.terer.rere");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse =
                @"{""statusCode"": 200,""message"": ""Payment statement was received.""}";
            DispatcherMessage.ResponseHeaders.Add("x-ip-date-time-gregorian", new string[] { "2020-09-08T11:49:54" });
            DispatcherMessage.ResponseHeaders.Add("x-ip-date-time-solar", new string[] { "1399-06-18T11:49:54" });

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("DateTimeGregorian : 2020-09-08T11:49:54", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_InvalidData_failed_WithTokenInExtraValue()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.SetExtraValue("PaymentXmlRequest", "xmlDocument");
            DispatcherMessage.RequestHeaders.Add("x-message-type", new[] { "pacs.008" });
            DispatcherMessage.SetExtraValue("PolToken", "Bearer tetet.terer.rere");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse =
                @"{""statusCode"": 400,""message"": ""syntax error""}";
            DispatcherMessage.ResponseHeaders.Add("x-ip-date-time-gregorian", new string[] { "2020-09-08T11:49:54" });
            DispatcherMessage.ResponseHeaders.Add("x-ip-date-time-solar", new string[] { "1399-06-18T11:49:54" });


            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("DateTimeGregorian : 2020-09-08T11:49:54 ,", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Has_No_Token_InRedis()
        {
            await CacheService.RemoveKey("PolToken");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();


            await TokenMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"  {
    ""access_token"": ""token.token.token"",
    ""refresh_token"": ""refreshtoken.Ref.ref"",
    ""refresh_expires_in"": 18000,
    ""not-before-policy"": 1592115650,
    ""scope"": ""ip-participant"",
    ""token_type"": ""bearer"",
    ""session_state"": ""Valid"",
    ""expires_in"": 3000
   }";
            DispatcherMessage.SmallReqResModel.EsbResponseTimes = DateTime.Now.ToString();
            DispatcherMessage.ResponseHeaders.Add("x-ip-date-time-gregorian", new string[] { DateTime.Now.ToString() });

            await TokenMediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var tokenInRedis = await CacheService.GetKey<string>("PolToken");
            var extraValue = DispatcherMessage.GetExtraValue<string>("PolToken");
            Assert.True(!string.IsNullOrEmpty(tokenInRedis));
            Assert.True(!string.IsNullOrEmpty(extraValue));
        }

        [Fact]
        public async Task Token_In_Redis()
        {
            await CacheService.SetKey("PolToken", @"  {
                                                         ""AccessToken"": ""token.token.token""                                                         
                                                       }");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await TokenMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var extraValue = DispatcherMessage.GetExtraValue<string>("PolToken");
            Assert.True(!string.IsNullOrEmpty(extraValue));
        }

        [Fact]
        public async Task Token_expired_InPayment_mediator()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.MediatorNamespaces = new List<string>()
            {
                "Mediator.Pol.CbiGetToken",
                "Mediator.Pol.CbiPayment"
            };

            DispatcherMessage.SetExtraValue("PaymentXmlRequest", "xmlDocument");
            DispatcherMessage.RequestHeaders.Add("x-message-type", new[] { "pacs.008" });

            await TokenMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse =
                @"{""statusCode"": 401,""message"": ""token Expired""}";
            DispatcherMessage.ResponseHeaders.Add("x-ip-date-time-gregorian", new string[] { "2020-09-08T11:49:54" });
            DispatcherMessage.ResponseHeaders.Add("x-ip-date-time-solar", new string[] { "1399-06-18T11:49:54" });

            Assert.True(DispatcherMessage.MediatorIndex == 0);

        }


    }
}
