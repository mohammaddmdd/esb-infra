using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.GetkanonAndProject
{
    public class FlowTest : MediatorInitializer<Mediator.In.Hamyari.GetkanonAndProject.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel { EndPointUri = "http://10.100.8.106:12102/api/esbpanel/deposit/{0}/kanonAndProject" };
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
        }

        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""CustomerNumber"":"""",""BankerCode"":"""",""PanelType"":"""",""DepositNumber"":""""}"},
            new object[] {@"{""CustomerNumber"":"""",""BankerCode"":"""",""PanelType"":""EsbCustomerPishkhan"",""DepositNumber"":""223.8000.2595.1""}"},
            new object[] {@"{""CustomerNumber"":""401078"",""BankerCode"":""a"",""PanelType"":""EsbCustomerPishkhan"",""DepositNumber"":""223.8000.2595.1""}"},
            new object[] {@"{""CustomerNumber"":""401078"",""BankerCode"":"""",""PanelType"":"""",""DepositNumber"":""223.8000.2595.1""}"},
            new object[] {@"{""CustomerNumber"":""401078"",""BankerCode"":"""",""PanelType"":""EsbCustomerPishkhan"",""DepositNumber"":""""}"},
            new object[] {@"{""CustomerNumber"":""401078"",""BankerCode"":"""",""PanelType"":""a"",""DepositNumber"":""223.8000.2595.1""}"},


        };

        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""401078"",""BankerCode"":"""",""PanelType"":""EsbCustomerPishkhan"",""DepositNumber"":""223.8000.2595.1""} ");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
  ""kanon"": {
    ""code"": ""300"",
    ""name"": ""خیریه"",
    ""status"": 1
  },
  ""project"": {
    ""code"": ""12"",
    ""name"": ""آموزش"",
    ""status"": 1
  }
}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        

        [Fact]
        public async Task Mediator_Unauthorized_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""401078"",""BankerCode"":"""",""PanelType"":""EsbCustomerPishkhan"",""DepositNumber"":""223.8000.2595.1""} ");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :815", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_NoContent_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""401078"",""BankerCode"":"""",""PanelType"":""EsbCustomerPishkhan"",""DepositNumber"":""223.8000.2595.1""} ");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = HttpStatusCode.NoContent;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2940", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_NotFound_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""401078"",""BankerCode"":"""",""PanelType"":""EsbCustomerPishkhan"",""DepositNumber"":""223.8000.2595.1""} ");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = HttpStatusCode.NotFound;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1122", DispatcherMessage.EndPointResponse.Replace('"', ' '));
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
