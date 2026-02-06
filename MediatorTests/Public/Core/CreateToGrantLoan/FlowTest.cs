using System;
using System.Collections.Generic;
using System.Text;
using UnitTest.Infrastructure;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace MediatorTests.Public.Core.CreateToGrantLoan
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.CreateToGrantLoan.Mediator>
    {

        public static Dictionary<string, object> ValidData => GetValidData();

        [Fact]
        public async Task Mediator_Succeess()
        {
            DispatcherMessage.BodyBytes = ValidData.ToJson().ConvertToBytes();
            DispatcherMessage.Client.Id = 3109;
            DispatcherMessage.Client.OrganizationCodes[0] = "1001";
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<list>
                              <com.fanap.business.loan.valueobjects.SearchLoanFileVO>
                                <number>1-1369000-10074-15</number>
                                <title>اکبر اکبري يزدآبادي-پاد</title>
                                <installmentCount>2</installmentCount>
                                <debtAmount>1000</debtAmount>
                                <currencyName>ريال</currencyName>
                                <currencySwiftCode>IRR</currencySwiftCode>
                                <fileState>پرداخت تسهيلات</fileState>
                                <fileStatus>GIVE_LOAN</fileStatus>
                                <remainingMainAmount>1000</remainingMainAmount>
                                <customerNumber>10074</customerNumber>
                                <customerName>اکبر اکبري يزدآبادي</customerName>
                                <rsCode>LO_312</rsCode>
                                <transactionCode>-1</transactionCode>
                                <otherValues/>
                                <errorMessage>مبلغ اعطایی از مانده پرداخت نشده بیشتر است.</errorMessage>
                                <responseTimeMillis>8299</responseTimeMillis>
                                <requestDateTime>1399/09/20-13:06.44.270</requestDateTime>
                                <responseDateTime>1399/09/20-13:06.52.569</responseDateTime>
                              </com.fanap.business.loan.valueobjects.SearchLoanFileVO>
                            </list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Theory]
        [InlineData("TransactionId")]
        [InlineData("TransactionId", "InValid")]
        [InlineData("CustomerNumber")]
        [InlineData("LoanTypeCode")]
        [InlineData("LoanTypeCode", "")]
        [InlineData("EconomicalSectionCode")]
        [InlineData("Amount")]
        [InlineData("Duration")]
        [InlineData("Description")]
        [InlineData("Description", "")]
        [InlineData("SpecialSanctionNumber")]
        [InlineData("SpecialSanctionNumber", "InValidNumber")]
        [InlineData("ApprovalReference")]
        [InlineData("ApprovalReference", "InValidNumber")]
        [InlineData("SanctionDuration")]
        [InlineData("ReasonTypeCode")]
        [InlineData("ReasonTypeCode", "InValidNumber")]
        [InlineData("ResourceCode")]
        [InlineData("CurrencySwiftCode")]
        [InlineData("CurrencySwiftCode", "InValid")]
        [InlineData("InquiryNumber")]
        [InlineData("InquiryNumber", "InValidNumber")]
        [InlineData("GrantAmount")]
        [InlineData("IsProgressive")]
        [InlineData("UseType")]
        [InlineData("ConsumptionPlaceCode")]
        [InlineData("IsicEconomicalSection")]
        [InlineData("IsicEconomicalSection", "InValidNumber")]
        [InlineData("IsicSubEconomicalSection")]
        [InlineData("IsicSubEconomicalSection", "InValidNumber")]
        [InlineData("AccountNumber")]
        [InlineData("AccountNumber", "")]
        [InlineData("ManualId")]
        [InlineData("ManualId", "")]
        [InlineData("GrantDepositNumber")]
        [InlineData("GrantDepositNumber", "")]
        public async Task Mediator_EssentialParam_1038(string ParamName, object InvalidValue = null)
        {
            var request = ValidData;
            if (InvalidValue == null)
                request.Remove(ParamName);
            else
                request[ParamName] = InvalidValue;


            DispatcherMessage.BodyBytes = request.ToJson().ConvertToBytes();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        private static Dictionary<string, object> GetValidData()
        {
            var result = new Dictionary<string, object>()
            {
                {"TransactionId", "C3109-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3497"},
                {"CustomerNumber", 10074},
                {"LoanTypeCode", "1369000"},
                {"EconomicalSectionCode", "5"},
                {"Amount", 1000},
                {"Duration", 2},
                {"Description", "testi"},
                {"Guarantor", new int[] { 10194, 10209 }},
                {"GuaranteePercent", new int[] { 100, 100 }},
                {"InstallmentCount", null},
                {"InstallmentPeriod", null},
                {"PeriodAmount", new int[] { 510, 510 }},
                {"PeriodInterest", new int[] { 1000000, 2000000 }},
                {"PeriodDate", new string[] { "1399/09/10", "1399/11/10" }},
                {"SpecialSanctionNumber", "10"},
                {"ApprovalReference", "519"},
                {"SanctionDuration", 10},
                {"ReasonTypeCode", "01"},
                {"ResourceCode", "0"},
                {"CurrencySwiftCode", "IRR"},
                {"InquiryNumber", "12"},
                {"DontNeedInquiryNumber", true},
                {"AssuranceSerial", new string[]{ "104760", "102841" } },
                { "AssuranceUsedCost", new int[] { 1000, 2000 }},
                {"GrantAmount", 1000},
                {"GrantEffectiveDate", "1399/08/11"},
                {"IsProgressive", true},
                {"UseType", 30},
                {"ConsumptionPlaceCode", 100},
                {"IsicEconomicalSection", "16"},
                {"IsicSubEconomicalSection", "9500"},
                {"GrantConditionTitle", "تدريجي نامساوي"},
                {"AccountNumber", "1-1-2505-IRR-1"},
                {"BreakPeriod", 0},
                {"PreferedRate", 0},
                {"ManualId", "1001-2230"},
                {"GrantDepositNumber", "1.20.1357.3"}
            };

            return result;

        }

    }
}
