using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using Mediator.In.Core.CanWithdrawDeposit;

namespace MediatorTests.Public.Core.CanWithdrawDeposit
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.CanWithdrawDeposit.Mediator>
    {

        [Fact]
        public async Task Mediator_WhenDataIsValid_RerurnSuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<WithdrawRightVO>(DispatcherMessage.EndPointResponse);
            Assert.NotNull(result);
            Assert.Equal("1", result.RsCode);
        }

        [Fact]
        public async Task Mediator_EmptyCustomerNumbers_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
""CustomerNumbers"":""[]"", ""DepositNumber"": ""1.10.21.15"" , ""Date"":""1399/02/14"", ""Amount"" : ""10000000""}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_EmptyDepositNumber_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
""CustomerNumbers"":""[""21"",""2000""]"", ""DepositNumber"": """" , ""Date"":""1399/02/14"", ""Amount"" : ""10000000""}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_EmptyDate_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
""CustomerNumbers"":""[""21"",""2000""]"", ""DepositNumber"": ""1.10.21.15"" , ""Date"":"""", ""Amount"" : ""10000000""}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_InvalidDate_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
""CustomerNumbers"":""[""21"",""2000""]"", ""DepositNumber"": ""1.10.21.15"" , ""Date"":""1399-02-14"", ""Amount"" : ""10000000""}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        private static string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.deposit.valueobjects.WithdrawRightVO>
              <depositNumber>1.10.21.15</depositNumber>
              <date>1399/02/14</date>
              <customerNumbers>
                <long>21</long>
                <long>2000</long>
              </customerNumbers>
              <rsCode>DE_01</rsCode>
              <transactionCode>-1</transactionCode>
              <otherValues/>
              <errorMessage></errorMessage>
              <responseTimeMillis>3900</responseTimeMillis>
              <requestDateTime>1400/08/11-15:07.02.912</requestDateTime>
              <responseDateTime>1400/08/11-15:07.06.812</responseDateTime>
            </com.fanap.business.deposit.valueobjects.WithdrawRightVO>";

        }
    }
}
