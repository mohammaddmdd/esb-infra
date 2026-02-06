using Mediator.In.Core.AddAutoReceiveInstallment.Models;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.AddAutoReceiveInstallment
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.AddAutoReceiveInstallment.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.AddAutoReceiveInstallment.Mediator>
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
            public async Task Mediator_WhenDataIsDuplicate_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>LO_01</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage></errorMessage>
                      <responseTimeMillis>21117</responseTimeMillis>
                      <requestDateTime>1400/09/11-11:28.14.316</requestDateTime>
                      <responseDateTime>1400/09/11-11:28.35.433</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
            }

            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>LO_98</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage>براي اين پرونده قبلاً پرداخت قسط خودکار تعريف شده است</errorMessage>
                      <responseTimeMillis>18708</responseTimeMillis>
                      <requestDateTime>1400/09/11-11:26.17.202</requestDateTime>
                      <responseDateTime>1400/09/11-11:26.35.910</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
            }
            #endregion
        }
    }
}
