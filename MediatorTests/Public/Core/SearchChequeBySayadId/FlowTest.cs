using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using Mediator.In.core.SearchChequeBySayadId.Models;
namespace MediatorTests.Public.Core.SearchChequeBySayadId
{
    public class FlowTest: MediatorInitializer<Mediator.In.core.SearchChequeBySayadId.Mediator>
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
        public async Task Mediator_InvalidData_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
""SayadId"":""51181059105"",}");
            await Assert.ThrowsAsync<MediatorException>(async () => {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_EmptyData_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
""SayadId"":"""",}");
            await Assert.ThrowsAsync<MediatorException>(async () => {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }      
        private static string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.deposit.valueobjects.cheque.ChequeSearchLightVO>
          <chequeNumber>1500/001030</chequeNumber>
          <commitedChequeDeposit>201.20.101114.2</commitedChequeDeposit>
          <chequeState>ثبت شده</chequeState>
          <codeState>CS_03</codeState>
          <rsCode>DE_01</rsCode>
          <transactionCode>-1</transactionCode>
          <otherValues/>
          <errorMessage></errorMessage>
          <responseTimeMillis>2395</responseTimeMillis>
          <requestDateTime>1400/09/18-09:19.06.417</requestDateTime>
          <responseDateTime>1400/09/18-09:19.08.812</responseDateTime>
        </com.fanap.business.deposit.valueobjects.cheque.ChequeSearchLightVO>";
        }

    }
}
