using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.Core.CalculateLifeInsuranceAmount
{
    public class FlowTest : MediatorInitializer<Mediator.Core.CalculateLifeInsuranceAmount.Mediator>
    {
        public static IEnumerable<object[]> InvalidData = new List<object[]>
        {
            new object[]
            {
                @"{
    ""LoanTypeCode"": """",
    ""Amount"": ""5000000"",
    ""Duration"": ""5"",
    ""LifeInsuranceCompanyCode"": ""017017"",
    ""CustomerNumber"": ""33143"",
    ""EconomicalSectionCode"": ""2-1"",
    ""BreakPeriod"": ""24"",
    ""GrantConditionTitle"": ""يکجا - يکجا""
}"
            },
            new object[]
            {
                @"{
    ""LoanTypeCode"": ""017017"",
    ""Duration"": ""5"",
    ""LifeInsuranceCompanyCode"": ""017017"",
    ""CustomerNumber"": ""33143"",
    ""EconomicalSectionCode"": ""2-1"",
    ""BreakPeriod"": ""24"",
    ""GrantConditionTitle"": ""يکجا - يکجا""
}"
            },
            new object[]
            {
                @"{
    ""LoanTypeCode"": ""017017"",
    ""Amount"": ""5000000"",
    ""LifeInsuranceCompanyCode"": ""017017"",
    ""CustomerNumber"": ""33143"",
    ""EconomicalSectionCode"": ""2-1"",
    ""BreakPeriod"": ""24"",
    ""GrantConditionTitle"": ""يکجا - يکجا""
}"
            },
            new object[]
            {
                @"{
    ""LoanTypeCode"": ""017017"",
    ""Amount"": ""5000000"",
    ""Duration"": ""5"",
    ""LifeInsuranceCompanyCode"": """",
    ""CustomerNumber"": ""33143"",
    ""EconomicalSectionCode"": ""2-1"",
    ""BreakPeriod"": ""24"",
    ""GrantConditionTitle"": ""يکجا - يکجا""
}"
            },
            new object[]
            {
                @"{
    ""LoanTypeCode"": ""017017"",
    ""Amount"": ""5000000"",
    ""Duration"": ""5"",
    ""LifeInsuranceCompanyCode"": ""017017"",
    ""CustomerNumber"": """",
    ""EconomicalSectionCode"": ""2-1"",
    ""BreakPeriod"": ""24"",
    ""GrantConditionTitle"": ""يکجا - يکجا""
}"
            },
            new object[]
            {
                @"{
    ""LoanTypeCode"": ""017017"",
    ""Amount"": ""5000000"",
    ""Duration"": ""5"",
    ""LifeInsuranceCompanyCode"": ""017017"",
    ""CustomerNumber"": ""33143"",
    ""EconomicalSectionCode"": """",
    ""BreakPeriod"": ""24"",
    ""GrantConditionTitle"": ""يکجا - يکجا""
}"
            },
            new object[]
            {
                @"{
    ""LoanTypeCode"": ""017017"",
    ""Amount"": ""5000000"",
    ""Duration"": ""5"",
    ""LifeInsuranceCompanyCode"": ""017017"",
    ""CustomerNumber"": ""33143"",
    ""EconomicalSectionCode"": ""2-1"",
    ""BreakPeriod"": ""a"",
    ""GrantConditionTitle"": ""يکجا - يکجا""
}"
            }
            ,
            new object[]
            {
                @"{
    ""LoanTypeCode"": ""017017"",
    ""Amount"": ""5000000"",
    ""Duration"": ""5"",
    ""LifeInsuranceCompanyCode"": ""017017"",
    ""CustomerNumber"": ""33143"",
    ""EconomicalSectionCode"": ""2-1"",
    ""BreakPeriod"": ""24"",
    ""GrantConditionTitle"": ""يکجا - يکجا"",
    ""BreakPeriodToMonth"":""a""
}"
            } ,
            new object[]
            {
                @"{
    ""LoanTypeCode"": ""017017"",
    ""Amount"": ""5000000"",
    ""Duration"": ""a"",
    ""LifeInsuranceCompanyCode"": ""017017"",
    ""CustomerNumber"": ""33143"",
    ""EconomicalSectionCode"": ""2-1"",
    ""BreakPeriod"": ""24"",
    ""GrantConditionTitle"": ""يکجا - يکجا"",
    ""BreakPeriodToMonth"":""""
}"
            } ,
            new object[]
            {
                @"{
    ""LoanTypeCode"": ""017017"",
    ""Amount"": ""5000000"",
    ""Duration"": ""5"",
    ""LifeInsuranceCompanyCode"": ""017017"",
    ""CustomerNumber"": ""33143"",
    ""EconomicalSectionCode"": ""2-1"",
    ""BreakPeriod"": ""24"",
    ""GrantConditionTitle"": ""يکجا - يکجا"",
    ""BreakPeriodToMonth"":"""",
    ""Section"":""a""
}"
            }
            ,
            new object[]
            {
                @"{
    ""LoanTypeCode"": ""017017"",
    ""Amount"": ""5000000"",
    ""Duration"": ""5"",
    ""LifeInsuranceCompanyCode"": ""017017"",
    ""CustomerNumber"": ""33143"",
    ""EconomicalSectionCode"": ""2-1"",
    ""BreakPeriod"": ""24"",
    ""GrantConditionTitle"": ""يکجا - يکجا"",
    ""BreakPeriodToMonth"":"""",
    ""InstallmentPeriod"":""a""
}"
            } ,
            new object[]
            {
                @"{
    ""LoanTypeCode"": ""017017"",
    ""Amount"": ""5000000"",
    ""Duration"": ""5"",
    ""LifeInsuranceCompanyCode"": ""017017"",
    ""CustomerNumber"": ""33143"",
    ""EconomicalSectionCode"": ""2-1"",
    ""BreakPeriod"": ""24"",
    ""GrantConditionTitle"": ""يکجا - يکجا"",
    ""BreakPeriodToMonth"":"""",
    ""InstallmentCount"":""a""
}"
            }
        };

        [Fact]
        public async Task Mediator_ValidData_RsCode1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""LoanTypeCode"": ""017017"",
    ""Amount"": ""5000000"",
    ""Duration"": ""5"",
    ""LifeInsuranceCompanyCode"": ""017017"",
    ""CustomerNumber"": ""33143"",
    ""EconomicalSectionCode"": ""2-1"",
    ""BreakPeriod"": ""24"",
    ""GrantConditionTitle"": ""يکجا - يکجا""
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.LifeInsuranceAmountReturnVO>
  <amount>1149984</amount>
  <rsCode>LO_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3853</responseTimeMillis>
  <requestDateTime>1400/03/29-08:59.11.477</requestDateTime>
  <responseDateTime>1400/03/29-08:59.15.330</responseDateTime>
</com.fanap.business.loan.valueobjects.LifeInsuranceAmountReturnVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(InvalidData))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
