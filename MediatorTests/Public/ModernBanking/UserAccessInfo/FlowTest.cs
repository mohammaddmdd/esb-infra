using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.ModernBanking.UserAccessInfo
{
    public class FlowTest : MediatorInitializer<Mediator.ModernBanking.UserAccessInfo.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""CustomerNumber"":"""",""Subsystem"":,""AuthenticationMethod"":}"},
            new object[] {@"{""CustomerNumber"":""1111111"",""Subsystem"":,""AuthenticationMethod"":}"},
            new object[] {@"{""CustomerNumber"":""1111111"",""Subsystem"":1,""AuthenticationMethod"":}"},
            new object[] {@"{""CustomerNumber"":""1111111"",""Subsystem"":,""AuthenticationMethod"":1}"},
            new object[] {@"{""CustomerNumber"":"""",""Subsystem"":1,""AuthenticationMethod"":1}"},
            new object[] {@"{""CustomerNumber"":""1111111"",""Subsystem"":11,""AuthenticationMethod"":1}"},
            new object[] {@"{""CustomerNumber"":""1111111"",""Subsystem"":1,""AuthenticationMethod"":12}"},
            new object[] {@"{""CustomerNumber"":""1111111"",""Subsystem"":12,""AuthenticationMethod"":12}"},
            new object[] {@"{""CustomerNumber"":""1111c111"",""Subsystem"":1,""AuthenticationMethod"":1}"},
        };

        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""1111111"",""Subsystem"":1,""AuthenticationMethod"":1}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
[
  {
    ""userAccessId"": 2153,
    ""userName"": ""sajad496"",
    ""subsystem"": 1,
    ""authenticationMethod"": 1,
    ""state"": 1
  },
  {
    ""userAccessId"": 2154,
    ""userName"": ""hami496"",
    ""subsystem"": 1,
    ""authenticationMethod"": 1,
    ""state"": 1
  },
  {
    ""userAccessId"": 2155,
    ""userName"": ""sima222"",
    ""subsystem"": 1,
    ""authenticationMethod"": 1,
    ""state"": 1
  },
  {
    ""userAccessId"": 2157,
    ""userName"": ""sima4"",
    ""subsystem"": 1,
    ""authenticationMethod"": 1,
    ""state"": 1
  },
  {
    ""userAccessId"": 2158,
    ""userName"": ""sima496"",
    ""subsystem"": 1,
    ""authenticationMethod"": 1,
    ""state"": 1
  }
]";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task Mediator_InvalidData_ErrorUnauthorized()
        {
            DispatcherMessage.MediatorNamespaces = new List<string>
            {
                "Mediator.ModernBanking.GetToken",
                "Mediator.ModernBanking.UserAccessInfo"
            };
            DispatcherMessage.MediatorIndex = 1;

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""1111111"",""Subsystem"":1,""AuthenticationMethod"":1}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.Unauthorized;
            DispatcherMessage.EndPointResponse = @"{""code"":""Unauthorized"",""message"":""Authorize Failed""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.MediatorIndex == 0);
        }

        [Fact]
        public async Task Mediator_InvalidData_ErrorInternalServerError()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""1111111"",""Subsystem"":1,""AuthenticationMethod"":1}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            DispatcherMessage.EndPointResponse = @"{""message"":""پیام سیستم بانکداری"",""code"":""0""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess:false,", DispatcherMessage.EndPointResponse.Replace("\"", ""));
            Assert.Contains("RsCode:20", DispatcherMessage.EndPointResponse.Replace("\"", ""));
        }

        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

    }
}
