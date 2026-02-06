using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.SearchLoanTypebyCustomerNumber.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchLoanTypebyCustomerNumber

{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.SearchLoanTypebyCustomerNumber.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.SearchLoanTypebyCustomerNumber.Mediator>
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
            public async Task Mediator_WhenDataIsInValid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateCoreUnSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1122, result.RsCode);
            }

            #region
            private string GenerateSuccessCoreResponse()
            {
                return @"<list>
                          <com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO>
                            <code>19899</code>
                            <description>وجوه بدون اسناد زير خط</description>
                            <paymentMainDepositNumber>1.10.212112.1</paymentMainDepositNumber>
                            <mainDepositNumber>1.10.212112.1</mainDepositNumber>
                            <grantConditionVOS>
                              <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                                <minimumAmount>1000</minimumAmount>
                                <maximumAmount>999999999999999</maximumAmount>
                                <minimumContractDuration>1</minimumContractDuration>
                                <maximumContractDuration>100</maximumContractDuration>
                                <neededAssurancePercent>0</neededAssurancePercent>
                                <economicalSection>همه بخش های اقتصادی</economicalSection>
                              </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                              <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                                <minimumAmount>1000</minimumAmount>
                                <maximumAmount>999999999999999</maximumAmount>
                                <minimumContractDuration>1</minimumContractDuration>
                                <maximumContractDuration>100</maximumContractDuration>
                                <neededAssurancePercent>0</neededAssurancePercent>
                                <economicalSection>همه بخش های اقتصادی</economicalSection>
                              </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                              <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                                <minimumAmount>1</minimumAmount>
                                <maximumAmount>1000000000000000</maximumAmount>
                                <minimumContractDuration>1</minimumContractDuration>
                                <maximumContractDuration>1000</maximumContractDuration>
                                <neededAssurancePercent>0</neededAssurancePercent>
                                <economicalSection>همه بخش های اقتصادی</economicalSection>
                              </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                              <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                                <minimumAmount>1</minimumAmount>
                                <maximumAmount>1000000000000000</maximumAmount>
                                <minimumContractDuration>1</minimumContractDuration>
                                <maximumContractDuration>1000</maximumContractDuration>
                                <neededAssurancePercent>0</neededAssurancePercent>
                                <economicalSection>همه بخش های اقتصادی</economicalSection>
                              </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                              <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                                <minimumAmount>1000</minimumAmount>
                                <maximumAmount>1000000000000</maximumAmount>
                                <minimumContractDuration>1</minimumContractDuration>
                                <maximumContractDuration>1000</maximumContractDuration>
                                <neededAssurancePercent>0</neededAssurancePercent>
                                <economicalSection>همه بخش های اقتصادی</economicalSection>
                              </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                              <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                                <minimumAmount>1000</minimumAmount>
                                <maximumAmount>999999999999999</maximumAmount>
                                <minimumContractDuration>1</minimumContractDuration>
                                <maximumContractDuration>100</maximumContractDuration>
                                <neededAssurancePercent>0</neededAssurancePercent>
                                <economicalSection>همه بخش های اقتصادی</economicalSection>
                              </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                            </grantConditionVOS>
                            <hasGrantDeposit>false</hasGrantDeposit>
                            <MainBranchCode>1</MainBranchCode>
                            <PaymentMainBranchCode>1</PaymentMainBranchCode>
                            <rsCode>LO_01</rsCode>
                            <transactionCode>-1</transactionCode>
                            <otherValues/>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>3016</responseTimeMillis>
                            <requestDateTime>1400/09/30-09:04.35.946</requestDateTime>
                            <responseDateTime>1400/09/30-09:04.38.962</responseDateTime>
                          </com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO>
                            <com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO>
                            <code>19899</code>
                            <description>وجوه بدون اسناد زير خط</description>
                            <paymentMainDepositNumber>1.10.212112.1</paymentMainDepositNumber>
                            <mainDepositNumber>1.10.212112.1</mainDepositNumber>
                            <grantConditionVOS>
                              <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                                <minimumAmount>1000</minimumAmount>
                                <maximumAmount>999999999999999</maximumAmount>
                                <minimumContractDuration>1</minimumContractDuration>
                                <maximumContractDuration>100</maximumContractDuration>
                                <neededAssurancePercent>0</neededAssurancePercent>
                                <economicalSection>همه بخش های اقتصادی</economicalSection>
                              </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                              <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                                <minimumAmount>1000</minimumAmount>
                                <maximumAmount>999999999999999</maximumAmount>
                                <minimumContractDuration>1</minimumContractDuration>
                                <maximumContractDuration>100</maximumContractDuration>
                                <neededAssurancePercent>0</neededAssurancePercent>
                                <economicalSection>همه بخش های اقتصادی</economicalSection>
                              </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                              <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                                <minimumAmount>1</minimumAmount>
                                <maximumAmount>1000000000000000</maximumAmount>
                                <minimumContractDuration>1</minimumContractDuration>
                                <maximumContractDuration>1000</maximumContractDuration>
                                <neededAssurancePercent>0</neededAssurancePercent>
                                <economicalSection>همه بخش های اقتصادی</economicalSection>
                              </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                              <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                                <minimumAmount>1</minimumAmount>
                                <maximumAmount>1000000000000000</maximumAmount>
                                <minimumContractDuration>1</minimumContractDuration>
                                <maximumContractDuration>1000</maximumContractDuration>
                                <neededAssurancePercent>0</neededAssurancePercent>
                                <economicalSection>همه بخش های اقتصادی</economicalSection>
                              </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                              <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                                <minimumAmount>1000</minimumAmount>
                                <maximumAmount>1000000000000</maximumAmount>
                                <minimumContractDuration>1</minimumContractDuration>
                                <maximumContractDuration>1000</maximumContractDuration>
                                <neededAssurancePercent>0</neededAssurancePercent>
                                <economicalSection>همه بخش های اقتصادی</economicalSection>
                              </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                              <com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                                <minimumAmount>1000</minimumAmount>
                                <maximumAmount>999999999999999</maximumAmount>
                                <minimumContractDuration>1</minimumContractDuration>
                                <maximumContractDuration>100</maximumContractDuration>
                                <neededAssurancePercent>0</neededAssurancePercent>
                                <economicalSection>همه بخش های اقتصادی</economicalSection>
                              </com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO>
                            </grantConditionVOS>
                            <hasGrantDeposit>false</hasGrantDeposit>
                            <MainBranchCode>1</MainBranchCode>
                            <PaymentMainBranchCode>1</PaymentMainBranchCode>
                            <rsCode>LO_01</rsCode>
                            <transactionCode>-1</transactionCode>
                            <otherValues/>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>3016</responseTimeMillis>
                            <requestDateTime>1400/09/30-09:04.35.946</requestDateTime>
                            <responseDateTime>1400/09/30-09:04.38.962</responseDateTime>
                          </com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO>
                        </list>";
            }
            private string GenerateCoreUnSuccessResponse()
            {
                return @"<list/>";
            }
            #endregion
        }
    }
}
