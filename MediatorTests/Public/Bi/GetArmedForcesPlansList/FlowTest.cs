using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Bi.GetArmedForcesPlansList
{
    public class FlowTest : MediatorInitializer<Mediator.In.Bi.GetArmedForcesPlansList.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }

        [Fact]
        public async Task Mediator_WhenBankCodeEmpty_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""BankCode"":""""}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_InvalidData_ReturnUnsuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""BankCode"":""1""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""Report"":[]}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1122", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""BankCode"":""15""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
    ""Report"": [
        {
            ""PLAN_CODE"": ""1"",
            ""PLAN_NAME"": ""نويد""
        },
        {
            ""PLAN_CODE"": ""2"",
            ""PLAN_NAME"": ""هم پيمان""
        },
        {
            ""PLAN_CODE"": ""3"",
            ""PLAN_NAME"": ""نگين مهر""
        },
        {
            ""PLAN_CODE"": ""4"",
            ""PLAN_NAME"": ""نگين آتيه""
        },
        {
            ""PLAN_CODE"": ""5"",
            ""PLAN_NAME"": ""نگين اعتماد""
        },
        {
            ""PLAN_CODE"": ""6"",
            ""PLAN_NAME"": ""حاتم""
        },
        {
            ""PLAN_CODE"": ""7"",
            ""PLAN_NAME"": ""نيکان""
        },
        {
            ""PLAN_CODE"": ""8"",
            ""PLAN_NAME"": ""قوام""
        },
        {
            ""PLAN_CODE"": ""9"",
            ""PLAN_NAME"": ""سرباز""
        },
        {
            ""PLAN_CODE"": ""10"",
            ""PLAN_NAME"": ""سابا""
        }
    ]
}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
