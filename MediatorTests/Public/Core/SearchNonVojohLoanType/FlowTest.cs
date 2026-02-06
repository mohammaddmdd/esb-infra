using System.Threading.Tasks;
using Mediator.In.Core.SearchNonVojohLoanType.Models;
using Newtonsoft.Json;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchNonVojohLoanType
{
    public class FlowTest
    {
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.SearchNonVojohLoanType.Mediator>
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
  <com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO>
    <code>37</code>
    <description>تبديل بدهي بابت پيش پرداخت اعتبارات اسنادي داخلي ديداري بر پايه عقد مرابحه</description>
    <grantConditionVOS>
      <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
        <minimumAmount>1</minimumAmount>
        <maximumAmount>999999999999999</maximumAmount>
        <minimumContractDuration>1</minimumContractDuration>
        <maximumContractDuration>365</maximumContractDuration>
        <neededAssurancePercent>0</neededAssurancePercent>
        <economicalSection>همه بخش های اقتصادی</economicalSection>
      </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
    </grantConditionVOS>
    <hasGrantDeposit>false</hasGrantDeposit>
    <rsCode>LO_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>37300</responseTimeMillis>
    <requestDateTime>1400/10/08-13:00.25.554</requestDateTime>
    <responseDateTime>1400/10/08-13:01.02.854</responseDateTime>
  </com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO>
  <com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO>
    <code>56</code>
    <description>تسهيلات اعطائي مرابحه بابت اعتبار اسنادي داخلي - قسطي</description>
    <grantConditionVOS>
      <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
        <minimumAmount>1</minimumAmount>
        <maximumAmount>999999999999999</maximumAmount>
        <minimumContractDuration>1</minimumContractDuration>
        <maximumContractDuration>100</maximumContractDuration>
        <neededAssurancePercent>0</neededAssurancePercent>
        <economicalSection>همه بخش های اقتصادی</economicalSection>
      </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
    </grantConditionVOS>
    <hasGrantDeposit>false</hasGrantDeposit>
    <rsCode>LO_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>37301</responseTimeMillis>
    <requestDateTime>1400/10/08-13:00.25.554</requestDateTime>
    <responseDateTime>1400/10/08-13:01.02.855</responseDateTime>
  </com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO>
  <com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO>
    <code>2654445</code>
    <description>تسهيلات اعطائي مرابحه کپي بابت اعتبار اسنادي داخلي - يکجا</description>
    <grantConditionVOS>
      <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
        <minimumAmount>1</minimumAmount>
        <maximumAmount>999999999999999</maximumAmount>
        <minimumContractDuration>1</minimumContractDuration>
        <maximumContractDuration>365</maximumContractDuration>
        <neededAssurancePercent>0</neededAssurancePercent>
        <economicalSection>همه بخش های اقتصادی</economicalSection>
      </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
    </grantConditionVOS>
    <hasGrantDeposit>false</hasGrantDeposit>
    <rsCode>LO_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>37301</responseTimeMillis>
    <requestDateTime>1400/10/08-13:00.25.554</requestDateTime>
    <responseDateTime>1400/10/08-13:01.02.855</responseDateTime>
  </com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO>
</list>";
            }
            #endregion
        }
    }
}
