using Mediator.Pichak.DynamicInfoInquiry;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.DynamicInfoInquiry
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.DynamicInfoInquiry.Mediator>
    {
        public Mediator.Pichak.HeaderCalculator.Mediator HeaderCalculator =>
          (Mediator.Pichak.HeaderCalculator.Mediator)Activator.CreateInstance(typeof(Mediator.Pichak.HeaderCalculator.Mediator));

        public static IEnumerable<object[]> TestData;

        static FlowTest()
        {
            TestData = new List<object[]>
            {
                //valid 
                //new object[] { new RequestModel() { SayadId = "8870000001060530", Amount = 1000000000020, DueDate = "13980725", IdCode = "5399896011", IdType = 1 }.ToJson() },


                //SayadId
                new object[] { new RequestModel() { SayadId = "", Amount = 1000000000020, DueDate = "13980725", IdCode = "5399896011", IdType = 1 }.ToJson() },
                new object[] { new RequestModel() { Amount = 1000000000020, DueDate = "13980725", IdCode = "5399896011", IdType = 1 }.ToJson() },
                new object[] { new RequestModel() { SayadId = "8870000001060530000", Amount = 1000000000020, DueDate = "13980725", IdCode = "5399896011", IdType = 1 }.ToJson() },

                //Amount
                new object[] { new RequestModel() { SayadId = "8870000001060530", Amount = 10000000000200000 , DueDate = "13980725", IdCode = "5399896011", IdType = 1 }.ToJson() },

                //DueDate
                new object[] { new RequestModel() { SayadId = "8870000001060530", Amount = 1000000000020, IdCode = "5399896011", IdType = 1 }.ToJson() },
                new object[] { new RequestModel() { SayadId = "8870000001060530", Amount = 1000000000020, DueDate = "", IdCode = "5399896011", IdType = 1 }.ToJson() },
                new object[] { new RequestModel() { SayadId = "8870000001060530", Amount = 1000000000020, DueDate = "139807250", IdCode = "5399896011", IdType = 1 }.ToJson() },
                new object[] { new RequestModel() { SayadId = "8870000001060530", Amount = 1000000000020, DueDate = "13980732", IdCode = "5399896011", IdType = 1 }.ToJson() },

                //IdCode
                new object[] { new RequestModel() { SayadId = "8870000001060530", Amount = 1000000000020, DueDate = "13980725", IdType = 1 }.ToJson() },
                new object[] { new RequestModel() { SayadId = "8870000001060530", Amount = 1000000000020, DueDate = "13980725", IdCode = "", IdType = 1 }.ToJson() },

            };
        }

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidData(string testData)
        {
            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "123456";
            var callerBranchUserName = "";
            var customerAuthStatus = "0";
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"callerTerminalName",new []{ callerTerminalName } },
                {"callerBranchCode",new []{ callerBranchCode } },
                {"callerBranchUserName",new []{ callerBranchUserName } },
                {"customerAuthStatus",new []{ customerAuthStatus } }
            };

            await HeaderCalculator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_SuccessfulResponse()
        {
            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "123456";
            var callerBranchUserName = "";
            var customerAuthStatus = "0";
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"callerTerminalName",new []{ callerTerminalName } },
                {"callerBranchCode",new []{ callerBranchCode } },
                {"callerBranchUserName",new []{ callerBranchUserName } },
                {"customerAuthStatus",new []{ customerAuthStatus } }
            };
            await HeaderCalculator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new RequestModel() { SayadId = "8870000001060530", Amount = 1000000000020, DueDate = "13980725", IdCode = "5399896011", IdType = 1 }.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
            {
                {"requestTraceId",new []{ "123456" } }
             };

            DispatcherMessage.IsSuccessStatusCode = true;

            DispatcherMessage.EndPointResponse = "{\"holders\":[{\"name\":\"زمان احمدی \",\"idCode\":\"5399896011\",\"idType\":1}]}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1", response);
            Assert.Contains(@"RequestTraceId:123456", response);
        }

        [Fact]
        public async Task Mediator_FailedResponse_PichackFailedResponseModel()
        {
            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "123456";
            var callerBranchUserName = "";
            var customerAuthStatus = "0";
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"callerTerminalName",new []{ callerTerminalName } },
                {"callerBranchCode",new []{ callerBranchCode } },
                {"callerBranchUserName",new []{ callerBranchUserName } },
                {"customerAuthStatus",new []{ customerAuthStatus } }
            };

            await HeaderCalculator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new RequestModel() { SayadId = "8870000001060531", Amount = 1000000000020, DueDate = "13980725", IdCode = "5399896011", IdType = 1 }.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
            {
                {"requestTraceId",new []{ "123456" } }
             };
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = @"{""errorCode"": ""ICH104"",""errorMessage"": ""Owner customer has bounced cheque""}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:2036", response);
            Assert.Contains(@"RequestTraceId:123456", response);
        }

        [Fact]
        public async Task Mediator_FailedResponse_PichackFailedValidationResponseModel()
        {
            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "123456";
            var callerBranchUserName = "";
            var customerAuthStatus = "0";
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"callerTerminalName",new []{ callerTerminalName } },
                {"callerBranchCode",new []{ callerBranchCode } },
                {"callerBranchUserName",new []{ callerBranchUserName } },
                {"customerAuthStatus",new []{ customerAuthStatus } }
            };

            await HeaderCalculator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new RequestModel() { SayadId = "8870000001060532", Amount = 1000000000020, DueDate = "13980725", IdCode = "5399896011", IdType = 1 }.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
            {
             {"requestTraceId",new []{ "123456" } }
             };
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = "{\"errorCode\":\"SYS101\",\"errorMessage\":{\"accountOwners[0].idType\":\"must not be empty\",\"accountOwners[0].shahabId\":\"shahab id is not valid\"}}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1992", response);
            Assert.Contains(@"RequestTraceId:123456", response);
        }
    }
}
