using Xunit;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using System.Collections.Generic;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.In.Core.DeleteCustomerRelation.Models;

namespace MediatorTests.Public.Core.DeleteCustomerRelation
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.DeleteCustomerRelation.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.DeleteCustomerRelation.Mediator>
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
                return @"<com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>
                          <message>Done Successfully</message>
                          <rsCode>CU_01</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>35696</responseTimeMillis>
                          <requestDateTime>1400/06/20-17:40.00.010</requestDateTime>
                          <responseDateTime>1400/06/20-17:40.35.706</responseDateTime>
                        </com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>";
            }
            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>
                          <rsCode>CU_98</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage>شماره مشتری معتبر نیست</errorMessage>
                          <responseTimeMillis>23758</responseTimeMillis>
                          <requestDateTime>1400/06/10-16:25.25.839</requestDateTime>
                          <responseDateTime>1400/06/10-16:25.49.597</responseDateTime>
                        </com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>";
            }
            #endregion
        }

    }
}
