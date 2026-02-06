using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Bi.ValidationArmedForcesPlans
{
    public class FlowTest : MediatorInitializer<Mediator.In.Bi.ValidationArmedForcesPlans.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }


        [Fact]
        public async Task Mediator_WhenPlanCodeEmpty_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PlanCode"":"""",""CustomerNumber"":""1037601"",""DepositNumber"":""390.9012.1037601.1""}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_WhenDepositNumberInvalid_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PlanCode"":""5"",""CustomerNumber"":""1037601"",""DepositNumber"":""390.9012.1037601.1""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
  ""Report"": [
    {
      ""RESULT"": ""FALSE"",
      ""ERROR_CODE"": ""3"",
      ""ERROR_DESC"": ""شماره سپرده معتبر نميباشد""
    }
  ]
}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_WhenDepositNumberValid_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PlanCode"":""5"",""CustomerNumber"":""1037601"",""DepositNumber"":""390.9012.1037601.1""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
  ""Report"": [
    {
      ""RESULT"": ""TRUE"",
      ""ERROR_CODE"": """",
      ""ERROR_DESC"": """"
    }
  ]
}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
