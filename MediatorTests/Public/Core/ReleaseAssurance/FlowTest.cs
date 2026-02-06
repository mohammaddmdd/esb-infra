using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using Mediator.In.Core.ReleaseAssurance;

namespace MediatorTests.Public.Core.ReleaseAssurance
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.ReleaseAssurance.Mediator>
    {

        [Fact]
        public async Task Mediator_WhenDataIsValid_RerurnSuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(1, result.RsCode);
        }


        [Fact]
        public async Task Mediator_EmptySerial_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
        ""Serial"":""""}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_InvalidSerial_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
        ""Serial"":""#""}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }


        private static string GenerateSuccessCoreResponse()
        {
return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>CMPLEXPEND_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>40685</responseTimeMillis>
  <requestDateTime>1400/08/27-12:57.41.618</requestDateTime>
  <responseDateTime>1400/08/27-12:58.22.303</responseDateTime>
  </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
    }
}
