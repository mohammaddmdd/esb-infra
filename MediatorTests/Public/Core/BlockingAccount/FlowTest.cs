using Mediator.In.Core.BlockingAccount.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.BlockingAccount
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.BlockingAccount.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.BlockingAccount.Mediator>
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
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.service.valueobjects.BlockOrUnblockAccountInfoVO>
                          <traceNumber>19000979910</traceNumber>
                          <rsCode>DE_01</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>31231</responseTimeMillis>
                          <requestDateTime>1400/07/12-20:09.42.799</requestDateTime>
                          <responseDateTime>1400/07/12-20:10.14.030</responseDateTime>
                        </com.fanap.business.deposit.service.valueobjects.BlockOrUnblockAccountInfoVO>";
            }

            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.service.valueobjects.BlockOrUnblockAccountInfoVO>
                          <rsCode>DE_192</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage>فرمت تاریخ ورودی ( 1398/09 ) نامعتبر است.</errorMessage>
                          <responseTimeMillis>34117</responseTimeMillis>
                          <requestDateTime>1400/07/17-07:52.00.485</requestDateTime>
                          <responseDateTime>1400/07/17-07:52.34.602</responseDateTime>
                        </com.fanap.business.deposit.service.valueobjects.BlockOrUnblockAccountInfoVO>";
            }
            #endregion
        }
    }
}

