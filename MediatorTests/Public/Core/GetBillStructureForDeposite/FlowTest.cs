using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
namespace MediatorTests.Public.Core.GetBillStructureForDeposite
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.GetBillStructureForDeposite.Mediator>
    {
      
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""DepositNumber"":""""}"}
        };
        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_WithEmptyData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
        [Fact]
        public async Task Mediator_WithInvalidDepositNumber_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumber"":""1.10.10036""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositBillStructureVO>
  <rsCode>DE_06</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>2745</responseTimeMillis>
  <requestDateTime>1400/06/03-12:57.33.378</requestDateTime>
  <responseDateTime>1400/06/03-12:57.36.123</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DepositBillStructureVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumber"":""1.10.10036.18""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositBillStructureVO>
  <transferMoneyBillStructure>توضيحات</transferMoneyBillStructure>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>35537</responseTimeMillis>
  <requestDateTime>1400/06/03-12:55.59.902</requestDateTime>
  <responseDateTime>1400/06/03-12:56.35.439</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DepositBillStructureVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
