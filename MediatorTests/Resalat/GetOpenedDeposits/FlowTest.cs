using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.GetOpenedDeposits
{
    public class FlowTest : MediatorInitializer<Mediator.Hamyari.GetOpenedDeposits.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel { EndPointUri = "http://10.100.8.106:12102/api/esbpanel/customer/{0}/openedDeposits" };
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
        }

        [Fact]
        public async Task Mediator_ValidData_RsCode1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                'customerNumber': '295731',
                               'PanelType': 'EsbCustomerPishkhan',
                           }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"[{""DepositNumber"": ""223.8000.2595.1"",""Kanon"": {""Code"": ""00"",""Name"": ""12121"",""Status"": 2}}]";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidateRequest_MediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                               'customerNumber': '',
                               'PanelType': 'EsbCustomerPishkhan',
                                   }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_Unauthorized_RsCode2939()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                'customerNumber': '295731',
                               'PanelType': 'EsbCustomerPishkhan',
                           }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :815", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_NoContent_RsCode2940()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                'customerNumber': '295731',
                               'PanelType': 'EsbCustomerPishkhan',
                           }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = HttpStatusCode.NoContent;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2940,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_NotFound_RsCode1122()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                'customerNumber': '295731',
                               'PanelType': 'EsbCustomerPishkhan',
                           }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = HttpStatusCode.NotFound;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1122,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
