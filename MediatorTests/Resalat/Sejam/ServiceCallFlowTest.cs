using ServiceBus.ApiGateway.Core.Business.Models;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using FluentAssertions;
using System.Net;
using System.Collections.Generic;
using System.Text;

namespace MediatorTests.Resalat.Sejam
{
    public class ServiceCallFlowTest : MediatorInitializer<Mediator.Sejam.SejamServiceCall.Mediator>
    {
        #region properties  constructors
        private const string methodTypeKey = "methodeType";
        private const string routeKey = "route";
        private const string sejamUrl = "https://apisejam.test.com:58919/v1.1";

        public ServiceCallFlowTest()
        {
            DispatcherMessage.SetExtraValue("SejamToken", "someToken");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new EndPointModel();
            DispatcherMessage.EndPointModel.EndPointUri = sejamUrl;
        }
        #endregion

        [Fact]
        public async Task One_Sample_Of_Post_Test()
        {
            DispatcherMessage.RequestHeaders.Add(routeKey, new string[] { "/entryNodeOtp" });
            DispatcherMessage.RequestHeaders.Add(methodTypeKey, new string[] { "1" });
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            { 
             'mobile':'09122222222'
            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointModel.EndPointUri.Should().BeEquivalentTo(sejamUrl + "/entryNodeOtp");
        }

        [Fact]
        public async Task One_Sample_Of_Get_Test()
        {
            DispatcherMessage.RequestHeaders.Add(routeKey, new string[] { "/entryNodeServices/profiles/159***7137" });
            DispatcherMessage.RequestHeaders.Add(methodTypeKey, new string[] { "2" });
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            { 
             'mobile':'09122222222',
              'otp':'44511'
            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointModel.EndPointUri.Should().BeEquivalentTo(sejamUrl + "/entryNodeServices/profiles/159***7137");

        }
    }
}
