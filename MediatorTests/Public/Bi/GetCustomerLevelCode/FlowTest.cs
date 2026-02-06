using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Bi.GetCustomerLevelCode
{
    public class FlowTest : MediatorInitializer<Mediator.Bi.GetCustomerLevelCode.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
             new object[] {@"{""CustomerNumber"":,""ServiceCode"":""""}"},
             new object[] {@"{""CustomerNumber"":,""ServiceCode"":""DigiWash""}"},
             new object[] {@"{""CustomerNumber"":1718128,""ServiceCode"":""""}"},
             new object[] {@"{""CustomerNumber"":1718124455432348,""ServiceCode"":""DigiWash""}"},

        };

        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":1718128,""ServiceCode"":""DigiWash""}");
            DispatcherMessage.EndPointModel = new EndPointModel
            {
                EndPointUri = "test"
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"""grp_9""";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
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
