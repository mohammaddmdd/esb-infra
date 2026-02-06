using Mediator.In.Core.SendVerificationSms.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
namespace MediatorTests.Public.Core.SendVerificationSms
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.SendVerificationSms.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.SendVerificationSms.Mediator>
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
            public async Task Mediator_WhenDataIsInvalid_ReturnUnsuccess()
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
                return @"<com.fanap.business.deposit.service.valueobjects.VerificationSMSReturnVO>
  <verified>false</verified>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>15734</responseTimeMillis>
  <requestDateTime>1401/01/06-14:18.45.443</requestDateTime>
  <responseDateTime>1401/01/06-14:19.01.177</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.VerificationSMSReturnVO>";
            }
            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.service.valueobjects.VerificationSMSReturnVO>
  <verified>false</verified>
  <rsCode>DE_228</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>فرمت شماره تلفن نادرست است.</errorMessage>
  <responseTimeMillis>2169</responseTimeMillis>
  <requestDateTime>1401/01/06-14:20.15.089</requestDateTime>
  <responseDateTime>1401/01/06-14:20.17.258</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.VerificationSMSReturnVO>";
            }
            #endregion
        }
    }
}