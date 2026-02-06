using FluentAssertions;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
namespace MediatorTests.Public.SabteAhval.GetPersonImg
{
    public class FlowTest : MediatorInitializer<Mediator.SabteAhval.GetPersonImg.Mediator>
    {
        [Fact]
        public async Task Mediator_OutFlowSuccess()
        {
           
            DispatcherMessage.EndPointResponse = $@"<?xml version='1.0' encoding='UTF-8'?><S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/""><S:Body><ns0:getImageSmartResponse xmlns:ns0=""http://est""><return><image>/9j</image><message> </message></return></ns0:getImageSmartResponse></S:Body></S:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("RsCode :1", response);
           
        }
    }
}
