using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.UpdateLegalCustomer.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.UpdateLegalCustomer
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.UpdateLegalCustomer.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.UpdateLegalCustomer.Mediator>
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
            public async Task Mediator_WhenPictureIsInvalid_ReturnUnsuccess()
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
  <customerNumber>223121</customerNumber>
  <updateCellPhoneVerificationStatus>false</updateCellPhoneVerificationStatus>
  <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
  <isEnable>false</isEnable>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>7207</responseTimeMillis>
  <requestDateTime>1400/07/03-09:16.47.857</requestDateTime>
  <responseDateTime>1400/07/03-09:16.55.064</responseDateTime>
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
  <errorMessage>تصویر وارد شده نامعتبر است.</errorMessage>
  <responseTimeMillis>39562</responseTimeMillis>
  <requestDateTime>1400/08/22-11:20.49.524</requestDateTime>
  <responseDateTime>1400/08/22-11:21.29.086</responseDateTime>
</com.fanap.business.customer.valueobjects.SearchCustomerVO>";
            }
            #endregion
        }
    }
}
