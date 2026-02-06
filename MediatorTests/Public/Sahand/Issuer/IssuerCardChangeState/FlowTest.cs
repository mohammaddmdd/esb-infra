using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sahand.Issuer.IssuerCardChangeState
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.Sahand.CardChangeState.Mediator>
    {
        private static string GenerateDataModel(int trace, string iranianPAR, int status)
        {
            return $@"{{
                         ""Trace"": {trace},
                         ""IranianPAR"": ""{iranianPAR}"",
                         ""Status"": {status}
                      }}";
        }

        [Fact]
        public async Task Mediator_DontSendTrace_ThrowMediatorException()
        {
            var testData = GenerateDataModel(12345, "1234567890", 2);
            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("Trace");
            prop.Parent.Remove();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_InvalidTrace_ThrowMediatorException()
        {
            var testData = GenerateDataModel(123456789, "1234567890", 2);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_DontSendIranianPAR_ThrowMediatorException()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            var testData = GenerateDataModel(12345, "1234567890", 2);
            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("IranianPAR");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_InvalidIranianPAR_ThrowMediatorException()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            var testData = GenerateDataModel(12345, "123456789012345678901234567890", 2);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            //DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_DontSendStatus_ThrowMediatorException()
        {
            var testData = GenerateDataModel(12345, "1234567890", 2);
            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("IranianPAR");
            prop.Parent.Remove();

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_InvalidStatus_ThrowMediatorException()
        {
            var testData = GenerateDataModel(12345, "123456789012345678901234567890", 20000);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_ESBSuccessResponse()
        {
            var testData = GenerateDataModel(12345, "1234567890", 2);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @$"{{
                                                    ""IsSuccess"": true,
                                                    ""RsCode"": ""1"",
                                                    ""Message"": ""عملیات با موفقیت انجام شد""                                        
                                                    }}";

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"RsCode: 1", response);
        }

        [Fact]
        public async Task Mediator_ValidData_CardChangeStateSuccessResponse()
        {
            var testData = GenerateDataModel(12345, "1234567890", 0);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = $@"{{
                                                     ""status"": 0,
                                                     ""description"": ""توضیحات"",
                                                     ""result"": {{
                                                                    ""trace"":12345,
                                                                    ""tokenUniqueReference"": ""1000088"",
                                                                 }}
                                                     }}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains("RsCode:1", response);
        }
        [Fact]
        public async Task Mediator_InValidData_CardChangeStateFailedResponseWith_1651_RsCode()
        {
            var testData = GenerateDataModel(12345, "1234567890", 0);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = $@"{{
                                                     ""status"":400,
                                                     ""description"": ""خطا"",
                                                     ""result"": [{{
                                                                    ""Code"": ""INVALID_VALUE"",
                                                                    ""Param"": ""Param"",
                                                                    ""Values"": [{{ 
                                                                                ""Value1"":"""", 
                                                                                ""Value2"":""""
                                                                                }}],
                                                                    ""description"": ""desc"",
                                                                 }}]
                                                     }}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains("IsSuccess:false", response);
            Assert.Contains("RsCode:1651", response);
        }
        [Fact]
        public async Task Mediator_InValidData_CardChangeStateFailedResponseWith_0_RsCode()
        {
            var testData = GenerateDataModel(12345, "1234567890", 0);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = $@"{{
                                                     ""status"":400,
                                                     ""description"": ""خطا"",
                                                     ""result"": [{{
                                                                    ""Code"": ""INVALID_VALUE"",
                                                                    ""Param"": ""Param"",
                                                                    ""Values"": [{{ 
                                                                                ""Value1"":"""", 
                                                                                ""Value2"":""""
                                                                                }}],
                                                                    ""description"": ""desc"",
                                                                 }}]
                                                     }}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains("IsSuccess:false", response);
            Assert.Contains("RsCode:0", response);
        }
    }
}
