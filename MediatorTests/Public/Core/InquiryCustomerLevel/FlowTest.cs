using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;


namespace MediatorTests.Public.Core.InquiryCustomerLevel
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.InquiryCustomerLevel.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.ResponseHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }

        [Fact]
        public async Task Mediator_IsSuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'fromDate':'1399-09-09'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"[{'customerNumber': 661177,'customerLevel': 0},{'customerNumber': 10000002,'customerLevel': 1}]";
            DispatcherMessage.ResponseHeaders.Add("CorporateBanking-RequestTrackingCode", new string[] { "94bac5c7-8726-4148-8d06-7fb2ba2168c4" });
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RequestTrackingCode : 94bac5c7-8726-4148-8d06-7fb2ba2168c4", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsSuccessWithEmptyList()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'fromDate':'1399-09-09'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"[]";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1122", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsNotSuccessIfStatusCode400()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'fromDate':'1399-09-09'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsNotSuccessIfStatusCode500()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'fromDate':'1399-09-09'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1123", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IfInvalidDateFormat()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'fromDate':'13990909'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1207", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IfFromDateIsEmpty()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'fromDate':''}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
    }
}
