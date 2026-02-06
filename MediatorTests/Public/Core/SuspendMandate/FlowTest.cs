using Mediator.In.Core.SuspendMandate.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;


namespace MediatorTests.Public.Core.SuspendMandate
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.SuspendMandate.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.SuspendMandate.Mediator>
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
            public async Task Mediator_WhenGenerateUnSuccessCoreResponseWhenInputStateInvalid()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponseWhenInputStateInvalid();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenGenerateUnSuccessCoreResponseWhenInputIsInvalid()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponseWhenInputIsInvalid();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
        }
        private static string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.report.valueobjects.directdebit.SuspendMandateServiceVO>
  <mandateRequestId>10010</mandateRequestId>
  <suspendReasonDescription></suspendReasonDescription>
  <state>معلق</state>
  <rsCode>DD_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3588</responseTimeMillis>
  <requestDateTime>1401/02/28-09:44.32.775</requestDateTime>
  <responseDateTime>1401/02/28-09:44.36.363</responseDateTime>
</com.fanap.business.report.valueobjects.directdebit.SuspendMandateServiceVO>";
        }
        private static string GenerateUnSuccessCoreResponseWhenInputStateInvalid()
        {
            return @"<com.fanap.business.report.valueobjects.directdebit.SuspendMandateServiceVO>
  <rsCode>DD_102</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>با توجه به تغییرات روی وضعیت مجوز، امکان تعلیق آن وجود ندارد</errorMessage>
  <responseTimeMillis>2245</responseTimeMillis>
  <requestDateTime>1400/11/10-11:17.15.474</requestDateTime>
  <responseDateTime>1400/11/10-11:17.17.719</responseDateTime>
</com.fanap.business.report.valueobjects.directdebit.SuspendMandateServiceVO>";
        }

        private static string GenerateUnSuccessCoreResponseWhenInputIsInvalid()
        {
            return @"<com.fanap.business.report.valueobjects.directdebit.SuspendMandateServiceVO>
  <rsCode>DD_118</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>مجوزی با شماره درخواست a یافت نشد</errorMessage>
  <responseTimeMillis>23556</responseTimeMillis>
  <requestDateTime>1401/03/17-13:02.19.511</requestDateTime>
  <responseDateTime>1401/03/17-13:02.43.067</responseDateTime>
</com.fanap.business.report.valueobjects.directdebit.SuspendMandateServiceVO>";
        }


    }
}