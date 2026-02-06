using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.EnableMandate.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.EnableMandate
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.EnableMandate.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.EnableMandate.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnRsCode1()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenDataInvalid_RerurnRsCode0()
            {
                DispatcherMessage.EndPointResponse = GenerateUnsuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenMandateRequestIdNotFound_RerurnRsCode0()
            {
                DispatcherMessage.EndPointResponse = GenerateUnsuccessCoreResponseWhenMandateRequestIdNotFound();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenMandateRequestIdIsEmpty_RerurnRsCode0()
            {
                DispatcherMessage.EndPointResponse = GenerateUnsuccessCoreResponseWhenMandateRequestIdIsEmpty();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region Private Methods
            private string GenerateSuccessCoreResponse()
            {
                return @"<com.fanap.business.report.valueobjects.directdebit.EnableMandateServiceVO>
  <mandateRequestId>10010</mandateRequestId>
  <latestDescription>علت از سر گرفتن</latestDescription>
  <state>از سر گرفته شده</state>
  <rsCode>DD_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>21360</responseTimeMillis>
  <requestDateTime>1401/02/28-10:11.11.065</requestDateTime>
  <responseDateTime>1401/02/28-10:11.32.425</responseDateTime>
</com.fanap.business.report.valueobjects.directdebit.EnableMandateServiceVO>";
            }

            private string GenerateUnsuccessCoreResponse()
            {
                return @"<com.fanap.business.report.valueobjects.directdebit.EnableMandateServiceVO>
  <rsCode>DD_104</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>با توجه به تغییرات روی وضعیت مجوز، امکان از سر گرفتن آن وجود ندارد</errorMessage>
  <responseTimeMillis>1798</responseTimeMillis>
  <requestDateTime>1400/11/10-11:24.03.023</requestDateTime>
  <responseDateTime>1400/11/10-11:24.04.821</responseDateTime>
</com.fanap.business.report.valueobjects.directdebit.EnableMandateServiceVO>";
            }

            private string GenerateUnsuccessCoreResponseWhenMandateRequestIdNotFound()
            {
                return @"<com.fanap.business.report.valueobjects.directdebit.EnableMandateServiceVO>
  <rsCode>DD_118</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>مجوزی با شماره درخواست 4084439772-123 یافت نشد</errorMessage>
  <responseTimeMillis>2396</responseTimeMillis>
  <requestDateTime>1401/03/17-10:25.38.966</requestDateTime>
  <responseDateTime>1401/03/17-10:25.41.362</responseDateTime>
</com.fanap.business.report.valueobjects.directdebit.EnableMandateServiceVO>";
            }

            private string GenerateUnsuccessCoreResponseWhenMandateRequestIdIsEmpty()
            {
                return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>DD_10</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>وارد کردن شماره درخواست الزامی می باشد .</errorMessage>
  <responseTimeMillis>18</responseTimeMillis>
  <requestDateTime>1401/02/28-14:10.55.766</requestDateTime>
  <responseDateTime>1401/02/28-14:10.55.784</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            }
            #endregion
        }
    }
}
