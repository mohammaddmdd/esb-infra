using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.UpdateRealCustomer.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.UpdateRealCustomer
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.UpdateRealCustomer.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.UpdateRealCustomer.Mediator>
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
            public async Task Mediator_WhenCustomerNumberIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1673, result.RsCode);
            }

            #region
            private string GenerateSuccessCoreResponse()
            {
                return @"<com.fanap.business.customer.valueobjects.SearchCustomerVO>
  <customerNumber>293112</customerNumber>
  <updateCellPhoneVerificationStatus>false</updateCellPhoneVerificationStatus>
  <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
  <isEnable>false</isEnable>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>39328</responseTimeMillis>
  <requestDateTime>1400/06/31-11:53.39.451</requestDateTime>
  <responseDateTime>1400/06/31-11:54.18.779</responseDateTime>
</com.fanap.business.customer.valueobjects.SearchCustomerVO>";
            }

            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.customer.valueobjects.SearchCustomerVO>
  <updateCellPhoneVerificationStatus>false</updateCellPhoneVerificationStatus>
  <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
  <isEnable>false</isEnable>
  <rsCode>CU_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>شماره مشتری معتبر نیست</errorMessage>
  <responseTimeMillis>37953</responseTimeMillis>
  <requestDateTime>1400/06/31-14:52.29.404</requestDateTime>
  <responseDateTime>1400/06/31-14:53.07.357</responseDateTime>
</com.fanap.business.customer.valueobjects.SearchCustomerVO>";
            }
            #endregion
        }
    }
}
