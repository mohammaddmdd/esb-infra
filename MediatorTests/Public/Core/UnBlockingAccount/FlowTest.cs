using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.UnBlockingAccount.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.UnBlockingAccount
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.UnBlockingAccount.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.UnBlockingAccount.Mediator>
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
            public async Task Mediator_WhenAccountNumberOrShebaIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1128, result.RsCode);
            }

            #region
            private string GenerateSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.service.valueobjects.BlockOrUnblockAccountInfoVO>
                          <rsCode>DE_01</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>5959</responseTimeMillis>
                          <requestDateTime>1400/07/12-19:20.10.702</requestDateTime>
                          <responseDateTime>1400/07/12-19:20.16.661</responseDateTime>
                        </com.fanap.business.deposit.service.valueobjects.BlockOrUnblockAccountInfoVO>";
            }

            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.service.valueobjects.BlockOrUnblockAccountInfoVO>
                            <rsCode>DE_44</rsCode>
                            <transactionCode>-1</transactionCode>
                            <otherValues/>
                            <errorMessage>سپرده ای با شبای IR14057003230401 وجود ندارد.</errorMessage>
                            <responseTimeMillis>29110</responseTimeMillis>
                            <requestDateTime>1400/07/12-20:27.49.432</requestDateTime>
                            <responseDateTime>1400/07/12-20:28.18.542</responseDateTime>
                            </com.fanap.business.deposit.service.valueobjects.BlockOrUnblockAccountInfoVO>";
            }
            #endregion
        }
    }
}
