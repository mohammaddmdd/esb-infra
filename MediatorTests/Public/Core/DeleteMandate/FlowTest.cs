using Mediator.In.Core.DeleteMandate.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;


namespace MediatorTests.Public.Core.DeleteMandate
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.DeleteMandate.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.DeleteMandate.Mediator>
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
            public async Task Mediator_WhenGenerateUnSuccessCoreResponseWhenInputInvalid()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponseWhenInputInvalid();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenGenerateUnSuccessCoreResponseWhenDataIsDuplicate()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponseWhenDataIsDuplicate();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
        }
        private static string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>DD_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>4884</responseTimeMillis>
  <requestDateTime>1401/02/10-15:42.55.520</requestDateTime>
  <responseDateTime>1401/02/10-15:43.00.404</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
        private static string GenerateUnSuccessCoreResponseWhenInputInvalid()
        {
            return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>DD_118</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>مجوزی با شماره درخواست 10000 یافت نشد</errorMessage>
  <responseTimeMillis>24</responseTimeMillis>
  <requestDateTime>1400/11/10-11:03.08.833</requestDateTime>
  <responseDateTime>1400/11/10-11:03.08.857</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private static string GenerateUnSuccessCoreResponseWhenDataIsDuplicate()
        {
            return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>GE_98</rsCode>
  <transactionCode>5cbbbf26-fb1d-4632-9485-81889b7a24ee_1651333380180_admin_255.255.255.255_1</transactionCode>
  <otherValues>
    <entry>
      <string>serviceTransactionDate</string>
      <string>1401/02/10</string>
    </entry>
  </otherValues>
  <errorMessage>شناسه منحصر به فرد سرویس تکراری است.</errorMessage>
  <responseTimeMillis>2310</responseTimeMillis>
  <requestDateTime>1401/03/02-08:56.32.703</requestDateTime>
  <responseDateTime>1401/03/02-08:56.35.014</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }


    }
}