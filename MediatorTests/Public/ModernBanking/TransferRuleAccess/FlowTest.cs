using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.ModernBanking.TransferRuleAccess
{
    public class FlowTest : MediatorInitializer<Mediator.ModernBanking.TransferRuleAccess.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
        }

        [Fact]
        public async Task Mediator_ValidData_RsCode1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""UserAccessId"": ""679""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"[
  {
    ""action"": 2000,
    ""sourceTransfer"": {
      ""type"": 1,
      ""value"": null
    },
    ""destTransfer"": {
      ""type"": 1,
      ""value"": null
    },
    ""periodKind"": 30,
    ""transferKind"": 1,
    ""transferAmount"": 9999999999999999.00,
    ""ceilingLimitationType"": 2,
    ""currency"": 840
  },
  {
    ""action"": 2001,
    ""sourceTransfer"": {
      ""type"": 1,
      ""value"": null
    },
    ""destTransfer"": {
      ""type"": 1,
      ""value"": null
    },
    ""periodKind"": 1,
    ""transferKind"": 1,
    ""transferAmount"": 100000.00,
    ""ceilingLimitationType"": 2,
    ""currency"": 364
  }
]";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidData_RsCode3019()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""UserAccessId"": ""10018""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            DispatcherMessage.EndPointResponse = @"{""code"":""9004"",""message"":""اطلاعات مورد نظر یافت نشد.""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :3019", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidData_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""UserAccessId"": """"}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
