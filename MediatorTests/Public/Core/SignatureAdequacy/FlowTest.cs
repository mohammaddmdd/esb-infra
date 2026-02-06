using Mediator.In.Core.SignatureAdequacy.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
namespace MediatorTests.Public.Core.SignatureAdequacy
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.SignatureAdequacy.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.SignatureAdequacy.Mediator>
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
                return @"<com.fanap.business.deposit.service.valueobjects.SignatoriesAdequacyVO>
                              <result>true</result>
                              <rsCode>DE_01</rsCode>
                              <transactionCode>-1</transactionCode>
                              <otherValues/>
                              <errorMessage></errorMessage>
                              <responseTimeMillis>7410</responseTimeMillis>
                              <requestDateTime>1400/07/08-10:38.46.404</requestDateTime>
                              <responseDateTime>1400/07/08-10:38.53.814</responseDateTime>
                            </com.fanap.business.deposit.service.valueobjects.SignatoriesAdequacyVO>";
            }
            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.service.valueobjects.SignatoriesAdequacyVO>
                              <result>false</result>
                              <rsCode>DE_410</rsCode>
                              <transactionCode>-1</transactionCode>
                              <otherValues/>
                              <errorMessage>مشتری به شماره 10010 جزء روابط سپرده نیست.</errorMessage>
                              <responseTimeMillis>4337</responseTimeMillis>
                              <requestDateTime>1400/07/08-10:41.18.099</requestDateTime>
                              <responseDateTime>1400/07/08-10:41.22.436</responseDateTime>
                            </com.fanap.business.deposit.service.valueobjects.SignatoriesAdequacyVO>";
            }
            #endregion
        }
    }
}