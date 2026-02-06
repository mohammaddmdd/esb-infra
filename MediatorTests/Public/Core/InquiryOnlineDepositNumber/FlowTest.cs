using Mediator.In.Core.InquiryOnlineDepositNumber.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.InquiryOnlineDepositNumber
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.InquiryOnlineDepositNumber.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.InquiryOnlineDepositNumber.Mediator>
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
            public async Task Mediator_WhenGenerateUnSuccessCoreResponse()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
        }
        private static string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.deposit.service.valueobjects.CustomersDepositsInfoResultVO>
                        <customersDepositsInfoVOList>
                          <com.fanap.business.deposit.service.valueobjects.CustomersDepositsInfoVO>
                            <depositNumber>1.8094.20200.1</depositNumber>
                            <depositIBAN>IR230570000180900020200501</depositIBAN>
                            <depositTypeNumber>8094</depositTypeNumber>
                            <rsCode>-1</rsCode>
                            <transactionCode>-1</transactionCode>
                            <otherValues/>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>0</responseTimeMillis>
                            <requestId></requestId>
                          </com.fanap.business.deposit.service.valueobjects.CustomersDepositsInfoVO>
                          <com.fanap.business.deposit.service.valueobjects.CustomersDepositsInfoVO>
                            <depositNumber>1.8094.21.1</depositNumber>
                            <depositIBAN>IR280570000180900000021501</depositIBAN>
                            <depositTypeNumber>8094</depositTypeNumber>
                            <rsCode>-1</rsCode>
                            <transactionCode>-1</transactionCode>
                            <otherValues/>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>0</responseTimeMillis>
                            <requestId></requestId>
                          </com.fanap.business.deposit.service.valueobjects.CustomersDepositsInfoVO>
                        </customersDepositsInfoVOList>
                        <rsCode>DE_01</rsCode>
                        <transactionCode>-1</transactionCode>
                        <otherValues/>
                        <errorMessage></errorMessage>
                        <responseTimeMillis>4534</responseTimeMillis>
                        <requestDateTime>1400/11/23-12:27.45.442</requestDateTime>
                        <responseDateTime>1400/11/23-12:27.49.976</responseDateTime>
                    </com.fanap.business.deposit.service.valueobjects.CustomersDepositsInfoResultVO>";
        }
        private static string GenerateUnSuccessCoreResponse()
        {
            return @"<com.fanap.business.deposit.service.valueobjects.CustomersDepositsInfoResultVO>
                       <customersDepositsInfoVOList/>
                       <rsCode>DE_35</rsCode>
                       <transactionCode>-1</transactionCode>
                       <otherValues/>
                       <errorMessage>شماره سپرده ای از این نوع برای مشتری مذکور وجود ندارد</errorMessage>
                       <responseTimeMillis>2165</responseTimeMillis>
                       <requestDateTime>1400/11/23-12:41.42.926</requestDateTime>
                       <responseDateTime>1400/11/23-12:41.45.091</responseDateTime>
                     </com.fanap.business.deposit.service.valueobjects.CustomersDepositsInfoResultVO>";
        }
    }
}