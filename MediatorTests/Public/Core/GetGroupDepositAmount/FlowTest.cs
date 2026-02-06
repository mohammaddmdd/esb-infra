using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.GetGroupDepositAmount.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetGroupDepositAmount
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.GetGroupDepositAmount.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.GetGroupDepositAmount.Mediator>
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

            #region
            private string GenerateSuccessCoreResponse()
            {
                return @"<list>
<com.fanap.business.deposit.service.valueobjects.DepositGroupInfoReturnVO>
<depositNumber>1.18.36151.3</depositNumber>
<depositGroupInfoVOList>
<com.fanap.business.deposit.service.valueobjects.DepositGroupInfoVO>
<currencyName>دلار آمريكا-مبادله اي</currencyName>
<currencyISOCode>840M</currencyISOCode>
<currencySwiftCode>USDM</currencySwiftCode>
<currentAmount>10</currentAmount>
<currentWithdrawableAmount>10</currentWithdrawableAmount>
</com.fanap.business.deposit.service.valueobjects.DepositGroupInfoVO>
<com.fanap.business.deposit.service.valueobjects.DepositGroupInfoVO>
<currencyName>پوند انگليس مبادله ايي</currencyName>
<currencyISOCode>826M</currencyISOCode>
<currencySwiftCode>GBPM</currencySwiftCode>
<currentAmount>390</currentAmount>
<currentWithdrawableAmount>390</currentWithdrawableAmount>
</com.fanap.business.deposit.service.valueobjects.DepositGroupInfoVO>
</depositGroupInfoVOList>
<rsCode>DE_01</rsCode>
<transactionCode>-1</transactionCode>
<otherValues/>
<errorMessage></errorMessage>
<responseTimeMillis>3344</responseTimeMillis>
<requestDateTime>1400/04/31-11:02.54.327</requestDateTime>
<responseDateTime>1400/04/31-11:02.57.671</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DepositGroupInfoReturnVO>
<com.fanap.business.deposit.service.valueobjects.DepositGroupInfoReturnVO>
<depositNumber>1.1331.11355.18</depositNumber>
<depositGroupInfoVOList>
<com.fanap.business.deposit.service.valueobjects.DepositGroupInfoVO>
<currencyName>ريال</currencyName>
<currencyISOCode>364</currencyISOCode>
<currencySwiftCode>IRR</currencySwiftCode>
<currentAmount>179987500</currentAmount>
<currentWithdrawableAmount>129987500</currentWithdrawableAmount>
</com.fanap.business.deposit.service.valueobjects.DepositGroupInfoVO>
</depositGroupInfoVOList>
<rsCode>DE_01</rsCode>
<transactionCode>-1</transactionCode>
<otherValues/>
<errorMessage></errorMessage>
<responseTimeMillis>3344</responseTimeMillis>
<requestDateTime>1400/04/31-11:02.54.327</requestDateTime>
<responseDateTime>1400/04/31-11:02.57.671</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DepositGroupInfoReturnVO>
</list>";
            }

            #endregion
        }
    }
}
