using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.RequestLoan
{
    public class FlowTest : MediatorInitializer<Mediator.Hamyari.RequestLoan.Mediator>
    {
        public  static  IEnumerable<object[]> invalidDatas  = new List<object[]>()
        {
            new object[] {@"{""customerNumber"": ""string"",""DepositNumber"": ""223.8000.2595.1"",""EconomicSectionTypeCode"": ""4-3"",""GrantDepositNumber"": ""888.204.139612.1"",""loanTypeCode"": ""3030"",""RuleDepositNumber"": ""319.100.2599.4"",""GrantConditionTypeCode"": 1,""loanScoreTypeCode"": 1,""ResourceTypeCode"": ""1111"",""ReasonId"": ""10"",""Amount"": ""100"",""Duration"": ""12"",""BreakPeriod"": ""12"",""Description"": ""test"",""LifeInsurance"": ""false"",""DepositToOther"": ""false"",""InstallmentCount"": ""12"",""InstallmentPeriod"": ""1"",""Rate"": ""35"",""BonusRate"": ""2"",""ManualCode"": ""2"",""LoanWagePercent"": ""1"",""RequirementMoneyPercent"": ""1"",""ValidationCode"": ""1212"",""ProjectCode"": ""1000"",""PanelType"":""EsbCustomerPishkhan"",""CustomerNum"":""401078""}"}, 
            new object[] {@"{""customerNumber"": ""401080"",""DepositNumber"": ""223.8000.2595.1"",""EconomicSectionTypeCode"": ""4-3"",""GrantDepositNumber"": ""888.204.139612.1"",""loanTypeCode"": """",""RuleDepositNumber"": ""319.100.2599.4"",""GrantConditionTypeCode"": 1,""loanScoreTypeCode"": 1,""ResourceTypeCode"": ""1111"",""ReasonId"": ""10"",""Amount"": ""100"",""Duration"": ""12"",""BreakPeriod"": ""12"",""Description"": ""test"",""LifeInsurance"": ""false"",""DepositToOther"": ""false"",""InstallmentCount"": ""12"",""InstallmentPeriod"": ""1"",""Rate"": ""35"",""BonusRate"": ""2"",""ManualCode"": ""2"",""LoanWagePercent"": ""1"",""RequirementMoneyPercent"": ""1"",""ValidationCode"": ""1212"",""ProjectCode"": ""1000"",""PanelType"":""EsbCustomerPishkhan"",""CustomerNum"":""401078""}"},
            new object[] {@"{""customerNumber"": ""401085"",""DepositNumber"": ""223.8000.2595.1"",""EconomicSectionTypeCode"": ""4-3"",""GrantDepositNumber"": ""888.204.139612.1"",""loanTypeCode"": ""3030"",""RuleDepositNumber"": ""319.100.2599.4"",""GrantConditionTypeCode"": 1,""loanScoreTypeCode"": 1,""ResourceTypeCode"": ""1111"",""ReasonId"": ""10"",""Amount"": ""100"",""Duration"": ""12"",""BreakPeriod"": ""12"",""Description"": ""test"",""LifeInsurance"": ""false"",""DepositToOther"": ""false"",""InstallmentCount"": ""12"",""InstallmentPeriod"": ""1"",""Rate"": ""35"",""BonusRate"": ""2"",""ManualCode"": ""2"",""LoanWagePercent"": ""1"",""RequirementMoneyPercent"": ""1"",""ValidationCode"": ""1212"",""ProjectCode"": ""1000"",""PanelType"":""TestPanel"",""CustomerNum"":""401078""}"},
            //valid SampleData    new object[] {@"{""customerNumber"": ""401078"",""DepositNumber"": ""223.8000.2595.1"",""EconomicSectionTypeCode"": ""4-3"",""GrantDepositNumber"": ""888.204.139612.1"",""loanTypeCode"": ""3030"",""RuleDepositNumber"": ""319.100.2599.4"",""GrantConditionTypeCode"": 1,""loanScoreTypeCode"": 1,""ResourceTypeCode"": ""1111"",""ReasonId"": ""10"",""Amount"": ""100"",""Duration"": ""12"",""BreakPeriod"": ""12"",""Description"": ""test"",""LifeInsurance"": ""false"",""DepositToOther"": ""false"",""InstallmentCount"": ""12"",""InstallmentPeriod"": ""1"",""Rate"": ""35"",""BonusRate"": ""2"",""ManualCode"": ""2"",""LoanWagePercent"": ""1"",""RequirementMoneyPercent"": ""1"",""ValidationCode"": ""1212"",""ProjectCode"": ""1000"",""PanelType"":""EsbCustomerPishkhan"",""CustomerNum"":""401078""}"},

        };
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""customerNumber"": ""401078"",
    ""DepositNumber"": ""223.8000.2595.1"",
    ""EconomicSectionTypeCode"": ""4-3"",
    ""GrantDepositNumber"": ""888.204.139612.1"",
    ""loanTypeCode"": ""3030"",
    ""RuleDepositNumber"": ""319.100.2599.3"",
    ""GrantConditionTypeCode"": 1,
    ""loanScoreTypeCode"": 1,
    ""ResourceTypeCode"": ""1111"",
    ""ReasonId"": ""10"",
    ""Amount"": ""100"",
    ""Duration"": ""12"",
    ""BreakPeriod"": ""12"",
    ""Description"": ""test"",
    ""LifeInsurance"": ""false"",
    ""DepositToOther"": ""false"",
    ""InstallmentCount"": ""12"",
    ""InstallmentPeriod"": ""1"",
    ""Rate"": ""35"",
    ""BonusRate"": ""2"",
    ""ManualCode"": ""2"",
    ""LoanWagePercent"": ""1"",
    ""RequirementMoneyPercent"": ""1"",
    ""ValidationCode"": ""1212"",
    ""ProjectCode"": ""1000"",
    ""PanelType"":""EsbCustomerPishkhan"",
    ""CustomerNum"":""401078""  
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
    ""requestVersion"": 475123,
    ""serialNumber"": ""2102/118363""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidData_Unsuccess()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""customerNumber"": ""401078"",
    ""DepositNumber"": ""223.8000.2595.1"",
    ""EconomicSectionTypeCode"": ""4-3"",
    ""GrantDepositNumber"": ""888.204.139612.1"",
    ""loanTypeCode"": ""3030"",
    ""RuleDepositNumber"": ""319.100.2599.4"",
    ""GrantConditionTypeCode"": 0,
    ""loanScoreTypeCode"": 1,
    ""ResourceTypeCode"": ""1111"",
    ""ReasonId"": ""10"",
    ""Amount"": ""100"",
    ""Duration"": ""12"",
    ""BreakPeriod"": ""12"",
    ""Description"": ""test"",
    ""LifeInsurance"": ""false"",
    ""DepositToOther"": ""false"",
    ""InstallmentCount"": ""12"",
    ""InstallmentPeriod"": ""1"",
    ""Rate"": ""35"",
    ""BonusRate"": ""2"",
    ""ManualCode"": ""2"",
    ""LoanWagePercent"": ""1"",
    ""RequirementMoneyPercent"": ""1"",
    ""ValidationCode"": ""1212"",
    ""ProjectCode"": ""1000"",
    ""PanelType"":""EsbCustomerPishkhan"",
    ""CustomerNum"":""401078""  
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            DispatcherMessage.EndPointResponse = @"{""modelStateErrors"":{""LifeInsurance"":[""وارد کردن 'بیمه عمر' ضروری است.""],""DepositToOther"":[""وارد کردن 'واریز به حساب سایر' ضروری است.""],""LoanScoreTypeCode"":[""وارد کردن 'کد نوع تشکیل پرونده' ضروری است."",""مقدار 'کد نوع تشکیل پرونده' نامعتبر می باشد""]},""errorCode"":5,""message"":""لطفا اطلاعات درخواست را به صورت صحیح و کامل وارد کنید.""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1038,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                }); 
           
        }

    }
}
