using System.Net;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.DeliverCard
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.DeliverCard.Mediator>
    {

        [Fact]
        public async Task SuccessFul()
        {
            var cardNumber = "5022295400000195";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($"{{'CardNumber':'{cardNumber}'}}");

            DispatcherMessage.EndPointModel = new EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Get, DispatcherMessage.HttpMethod);
            Assert.Equal(cardNumber, DispatcherMessage.EndPointModel.QueryStrings["cardPAN"]);
            Assert.Equal("deliverCard", DispatcherMessage.EndPointModel.QueryStrings["serviceName"]);


            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
</com.fanap.cms.service.valueobjects.ResponseVO>";


            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpStatusCode.OK, DispatcherMessage.StatusCode);
            Assert.Contains(" RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task UnSuccessFul_MandatoryField()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($"{{}}");
            try
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            }
            catch (MediatorException ex)
            {
                Assert.Equal(1038, ex.RsCode);
            }
        }


        [Fact]
        public async Task UnSuccessFul_DeliverState()
        {
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
  <rsCode>BusinessException</rsCode>
  <inputData>General</inputData>
  <message>وضعيت کارت مناسب تحويل نيست</message>
</com.fanap.cms.service.valueobjects.ResponseVO>";


            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Contains(" RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("Message:وضعيتکارتمناسبتحويلنيست", DispatcherMessage.EndPointResponse.Replace("\"", "").Replace(" ", ""));
            Assert.Equal(HttpStatusCode.OK, DispatcherMessage.StatusCode);

        }


        [Fact]
        public async Task UnSuccessFul_InvalidCard()
        {
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
  <rsCode>BusinessException</rsCode>
  <inputData>General</inputData>
  <message>اطلاعات ورودي صحيح نیست</message>
</com.fanap.cms.service.valueobjects.ResponseVO>";


            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Contains(" RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("Message:اطلاعاتوروديصحيحنیست", DispatcherMessage.EndPointResponse.Replace("\"", "").Replace(" ", ""));

            Assert.Equal(HttpStatusCode.OK, DispatcherMessage.StatusCode);

        }
    }
}
