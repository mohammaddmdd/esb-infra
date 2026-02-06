using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;


namespace MediatorTests.Public.Core.IsApproveTransferScore
{
    public class FlowTest : MediatorInitializer<Mediator.Core.IsApproveTransferScore.Mediator>
    {
        public static IEnumerable<object[]> InvalidData = new List<object[]>
        {
            new object[] {@"{""Identifier"": """", ""IsApprove"": 0}"},
            new object[] {@"{""Identifier"": """", ""IsApprove"": null}"},
            new object[] {@"{""Identifier"": ""0.0.0.0:8080$4219_1623242674074_admin_10.20.11.112_100"" }"}
        };

        [Fact]
        public async Task Mediator_ValidData_RsCode1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Identifier"": ""0.0.0.0:8080$4219_1623242674074_admin_10.20.11.112_100"", ""IsApprove"": 0}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.TransferScoreRequestVO>
  <identifier>0.0.0.0:8080$4448_1623247343713_admin_10.20.11.112_100</identifier>
  <statusValue>رد شده</statusValue>
  <statusCode>REQUEST_REJECTED</statusCode>
  <rsCode>LO_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3448</responseTimeMillis>
  <requestDateTime>1400/03/19-18:33.29.405</requestDateTime>
  <responseDateTime>1400/03/19-18:33.32.853</responseDateTime>
</com.fanap.business.loan.valueobjects.TransferScoreRequestVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Theory]
        [MemberData(nameof(InvalidData))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
