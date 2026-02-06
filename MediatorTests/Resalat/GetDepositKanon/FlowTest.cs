using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.GetDepositKanon
{
    public class FlowTest : MediatorInitializer<Mediator.Hamyari.GetDepositKanon.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel { EndPointUri = "http://10.100.8.106:12102/api/esbpanel/deposit/{0}/kanon" };
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
        }

        [Fact]
        public async Task Mediator_ValidData_RsCode1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                'customerNumber': '295731',
                'BankerCode': '',
                'PanelType': 'EsbCustomerPishkhan',
                'DepositNumber': '1.1.1.1'
            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                'code': '7777',
                'name': 'Ali Hamiar',
                'status': 1
            }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidateRequest_MediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                'customerNumber': '',
                'BankerCode': '',
                'PanelType': 'EsbCustomerPishkhan',
                'DepositNumber': '1.1.1.1'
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
                'BankerCode': '',
                'PanelType': 'EsbCustomerPishkhan',
                'DepositNumber': '1.1.1.1'
            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2939,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_NoContent_RsCode2940()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                'customerNumber': '295731',
                'BankerCode': '',
                'PanelType': 'EsbCustomerPishkhan',
                'DepositNumber': '1.1.1.0'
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
                'BankerCode': '',
                'PanelType': 'EsbCustomerPishkhan',
                'DepositNumber': '1.1.1.1'
            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = HttpStatusCode.NotFound;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1122,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
