using Mediator.In.Core.VerifySentCode.Model;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.VerifySentCode
{
    public class FlowTest
    {
        public FlowTest(MockDispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions.Add("CoreHttpUsecaseRunnerUsername", "Test");
            dispatcherMessage.ApiOptions.Add("CoreHttpUsecaseRunnerPassword", "Test");
            dispatcherMessage.ApiOptions.Add("CoreHttpUsecaseRunnerIP", "Test");
            dispatcherMessage.ApiOptions.Add("CoreHttpUsecaseRunnerCurrentBranch", "Test");
        }
        public class InflowTest : MediatorInitializer<Mediator.In.Core.VerifySentCode.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.VerifySentCode.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenDataIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
            }
            #region
            private string GenerateSuccessResponse()
            {
                return @"<com.fanap.business.deposit.service.valueobjects.VerificationSMSReturnVO>
                          <verified>true</verified>
                          <rsCode>DE_01</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>23419</responseTimeMillis>
                          <requestDateTime>1401/01/17-11:28.58.673</requestDateTime>
                          <responseDateTime>1401/01/17-11:29.22.092</responseDateTime>
                        </com.fanap.business.deposit.service.valueobjects.VerificationSMSReturnVO>";
            }
            private string GenerateUnSuccessResponse()
            {
                return @"<com.fanap.business.deposit.service.valueobjects.VerificationSMSReturnVO>
                          <verified>false</verified>
                          <rsCode>DE_227</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage>کد تایید نادرست است.</errorMessage>
                          <responseTimeMillis>15542</responseTimeMillis>
                          <requestDateTime>1401/01/07-08:48.04.710</requestDateTime>
                          <responseDateTime>1401/01/07-08:48.20.252</responseDateTime>
                        </com.fanap.business.deposit.service.valueobjects.VerificationSMSReturnVO>";
            }
            #endregion
        }
    }
}
