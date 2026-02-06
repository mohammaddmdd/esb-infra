using Mediator.In.Core.VerifySentCode.Model;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.ViewDepositGeneralInfo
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
        public class InflowTest : MediatorInitializer<Mediator.In.Core.ViewDepositGeneralInfo.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.ViewDepositGeneralInfo.Mediator>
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
                return @"<com.fanap.business.deposit.service.valueobjects.DepositGeneralInfoVO>
                          <depositTitle>سپرده حقيقي سرمايه گذاري كوتاه مدت حقيقي- ريالی غزاله جهاندوست مرغوب</depositTitle>
                          <depositTypeNumber>10</depositTypeNumber>
                          <isSpecial>false</isSpecial>
                          <isLongTerm>false</isLongTerm>
                          <rsCode>DE_01</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues>
                            <entry>
                              <string></string>
                              <string></string>
                            </entry>
                          </otherValues>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>18321</responseTimeMillis>
                          <requestDateTime>1401/01/07-13:53.36.394</requestDateTime>
                          <responseDateTime>1401/01/07-13:53.54.715</responseDateTime>
                        </com.fanap.business.deposit.service.valueobjects.DepositGeneralInfoVO>";
            }
            private string GenerateUnSuccessResponse()
            {
                return @"<com.fanap.business.deposit.service.valueobjects.DepositGeneralInfoVO>
                          <rsCode>DE_06</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage>سپرده ای با شماره 1.10.2 وجود ندارد.</errorMessage>
                          <responseTimeMillis>17033</responseTimeMillis>
                          <requestDateTime>1401/01/07-14:02.49.935</requestDateTime>
                          <responseDateTime>1401/01/07-14:03.06.968</responseDateTime>
                        </com.fanap.business.deposit.service.valueobjects.DepositGeneralInfoVO>";
            }
            #endregion
        }
    }
}

