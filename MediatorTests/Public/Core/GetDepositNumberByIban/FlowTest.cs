using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Core.GetDepositNumberByIban
{
    public class FlowTest : MediatorInitializer<Mediator.Core.GetDepositNumberByIban.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""IbanNumber"":""""}"},
              new object[] {@"{""IbanNumber"":""160570000101000240696001""}"},
        };
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""IbanNumber"":""IR160570000101000240696001""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.deposit.service.valueobjects.DepositNumberVO>
  <depositNumber>1.10.240696.1</depositNumber>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>5631</responseTimeMillis>
  <requestDateTime>1400/01/21-13:07.22.822</requestDateTime>
  <responseDateTime>1400/01/21-13:07.28.453</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DepositNumberVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_WhenIbanIsInvalid_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""IbanNumber"":""IR1605700001""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositNumberVO>
  <rsCode>DE_44</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>شماره شبا نامعتبر است.</errorMessage>
  <responseTimeMillis>6240</responseTimeMillis>
  <requestDateTime>1400/01/21-13:12.32.784</requestDateTime>
  <responseDateTime>1400/01/21-13:12.39.024</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DepositNumberVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("RsCode :1128", endpointResponse);
        }


        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

    }
}
