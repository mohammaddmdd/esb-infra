using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.SearchLoanTypebyCode.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchLoanTypebyCode
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.SearchLoanTypebyCode.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.SearchLoanTypebyCode.Mediator>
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
            public async Task Mediator_WhenLoanTypeCodeIsEmpty_RerurnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnsuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessCoreResponse()
            {
                return @"<com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO>
  <code>10006</code>
  <description>تسهيمي-HZ لطفا اصلاح نشود</description>
  <grantConditionVOS>
    <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
      <minimumAmount>1000</minimumAmount>
      <maximumAmount>999999999999999</maximumAmount>
      <minimumContractDuration>1</minimumContractDuration>
      <maximumContractDuration>100</maximumContractDuration>
      <neededAssurancePercent>0</neededAssurancePercent>
      <economicalSection>6-6-تست بخش اقتصادي</economicalSection>
      <guarantorCount>0</guarantorCount>
      <title>يکجا يکجا</title>
    </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
    <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
      <minimumAmount>1000</minimumAmount>
      <maximumAmount>999999999999999</maximumAmount>
      <minimumContractDuration>1</minimumContractDuration>
      <maximumContractDuration>100</maximumContractDuration>
      <neededAssurancePercent>0</neededAssurancePercent>
      <economicalSection>5-اقتصادي 33</economicalSection>
      <guarantorCount>0</guarantorCount>
      <title>يکجا قسط مساوي</title>
    </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
    <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
      <minimumAmount>1000</minimumAmount>
      <maximumAmount>999999999999999</maximumAmount>
      <minimumContractDuration>1</minimumContractDuration>
      <maximumContractDuration>100</maximumContractDuration>
      <neededAssurancePercent>0</neededAssurancePercent>
      <economicalSection>5-اقتصادي 33</economicalSection>
      <guarantorCount>0</guarantorCount>
      <title>تدريجي يکجا</title>
    </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
    <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
      <minimumAmount>1000</minimumAmount>
      <maximumAmount>1000000000000</maximumAmount>
      <minimumContractDuration>1</minimumContractDuration>
      <maximumContractDuration>1000</maximumContractDuration>
      <neededAssurancePercent>0</neededAssurancePercent>
      <economicalSection>همه بخش های اقتصادی</economicalSection>
      <guarantorCount>0</guarantorCount>
      <title>تدريجي-قسط مساوي - بيمه غيرنقدي</title>
    </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
  </grantConditionVOS>
  <hasGrantDeposit>false</hasGrantDeposit>
  <rsCode>LO_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3394</responseTimeMillis>
  <requestDateTime>1401/08/18-11:20.39.446</requestDateTime>
  <responseDateTime>1401/08/18-11:20.42.840</responseDateTime>
</com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO>
";
            }

            private string GenerateUnsuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>LO_1686</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>نوع تسهیلات خالی میباشد.</errorMessage>
  <responseTimeMillis>51</responseTimeMillis>
  <requestDateTime>1400/09/27-16:58.25.215</requestDateTime>
  <responseDateTime>1400/09/27-16:58.25.266</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            }
            #endregion
        }
    }
}
