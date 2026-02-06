using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.LoadCommissionGroupInfo
{
    public class FlowTest : MediatorInitializer<Mediator.Core.LoadCommissionGroupInfo.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""CommissionCode"": ""123"",
    ""GroupName"": ""کارمزد تکميل برات""
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<list>
  <com.fanap.business.gl.valueobjects.CommissionGroupVO>
    <groupName>کارمزد تکميل برات</groupName>
    <groupCode>BILL_OF_EXCHANGE_CREATE_COMMISSION</groupCode>
    <commissionGroupParams>
      <com.fanap.business.gl.valueobjects.CommissionGroupParam>
        <alias>مبلغ ثبت سفارش</alias>
        <code>BILL_OF_EXCHANGE_ORDER_REGISTRATION_CREATE</code>
      </com.fanap.business.gl.valueobjects.CommissionGroupParam>
      <com.fanap.business.gl.valueobjects.CommissionGroupParam>
        <alias>نرخ ارز ثبت سفارش</alias>
        <code>BILL_OF_EXCHANGE_ORDER_REGISTRATION_CURRENCY_RATE_CREATE</code>
      </com.fanap.business.gl.valueobjects.CommissionGroupParam>
      <com.fanap.business.gl.valueobjects.CommissionGroupParam>
        <alias>نرخ ارز دلار</alias>
        <code>BILL_OF_EXCHANGE_DOLLAR_RATE_CREATE</code>
      </com.fanap.business.gl.valueobjects.CommissionGroupParam>
      <com.fanap.business.gl.valueobjects.CommissionGroupParam>
        <alias>مبلغ کارمزد</alias>
        <code>BILL_OF_EXCHANGE_OPEN_COST_CREATE</code>
      </com.fanap.business.gl.valueobjects.CommissionGroupParam>
      <com.fanap.business.gl.valueobjects.CommissionGroupParam>
        <alias>مدت برات به ماه</alias>
        <code>BILL_OF_EXCHANGE_DURATION_CREATE</code>
      </com.fanap.business.gl.valueobjects.CommissionGroupParam>
      <com.fanap.business.gl.valueobjects.CommissionGroupParam>
        <alias>نرخ خرید دلار</alias>
        <code>BILL_OF_EXCHANGE_DOLLAR_BUY_RATE_RESOLVE_COMMITMENT</code>
      </com.fanap.business.gl.valueobjects.CommissionGroupParam>
      <com.fanap.business.gl.valueobjects.CommissionGroupParam>
        <alias>نرخ تسعیر دلار</alias>
        <code>BILL_OF_EXCHANGE_DOLLAR_EXCHANGE_RATE_RESOLVE_COMMITMENT</code>
      </com.fanap.business.gl.valueobjects.CommissionGroupParam>
      <com.fanap.business.gl.valueobjects.CommissionGroupParam>
        <alias>تعداد ماه بعد از 3 ماه</alias>
        <code>BILL_OF_EXCHANGE_NUMBER_OF_MONTHS_AFTER_THREE_MONTHS</code>
      </com.fanap.business.gl.valueobjects.CommissionGroupParam>
    </commissionGroupParams>
    <commissions>
      <com.fanap.business.gl.valueobjects.CommissionVO>
        <commissionCode>123</commissionCode>
        <commissionName>123</commissionName>
        <commissionTopicVOs>
          <com.fanap.business.gl.valueobjects.CommissionTopicVO>
            <ratio>1</ratio>
            <topicCode>2F2069</topicCode>
            <topicComment>کارمزد دريافتي</topicComment>
          </com.fanap.business.gl.valueobjects.CommissionTopicVO>
        </commissionTopicVOs>
        <reverseFormulaCode>GL_COMMISSION_7.443794908677736E10_کارمزد تکميل برات</reverseFormulaCode>
        <receiveFormulaCode>GL_COMMISSION_2.3320738058706174E11_کارمزد تکمیل برات</receiveFormulaCode>
        <receiveFuction>((a+2000)*c)</receiveFuction>
        <receiveFuctionParamName>((مبلغ ثبت سفارش+2000)*نرخ ارز دلار)</receiveFuctionParamName>
        <receiveFormulaAliases>
          <com.fanap.business.gl.valueobjects.CommissionFormulaAliasVO>
            <alias>مبلغ ثبت سفارش</alias>
            <variableName>a</variableName>
          </com.fanap.business.gl.valueobjects.CommissionFormulaAliasVO>
          <com.fanap.business.gl.valueobjects.CommissionFormulaAliasVO>
            <alias>نرخ ارز دلار</alias>
            <variableName>c</variableName>
          </com.fanap.business.gl.valueobjects.CommissionFormulaAliasVO>
        </receiveFormulaAliases>
        <reverseFuction>a+b</reverseFuction>
        <reverseFuctionParamName>مبلغ ثبت سفارش+نرخ ارز ثبت سفارش</reverseFuctionParamName>
        <reverseFormulaAliases>
          <com.fanap.business.gl.valueobjects.CommissionFormulaAliasVO>
            <alias>نرخ ارز ثبت سفارش</alias>
            <variableName>b</variableName>
          </com.fanap.business.gl.valueobjects.CommissionFormulaAliasVO>
          <com.fanap.business.gl.valueobjects.CommissionFormulaAliasVO>
            <alias>مبلغ ثبت سفارش</alias>
            <variableName>a</variableName>
          </com.fanap.business.gl.valueobjects.CommissionFormulaAliasVO>
        </reverseFormulaAliases>
      </com.fanap.business.gl.valueobjects.CommissionVO>
    </commissions>
    <rsCode>AC_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>2902</responseTimeMillis>
    <requestDateTime>1400/04/16-14:40.50.483</requestDateTime>
    <responseDateTime>1400/04/16-14:40.53.385</responseDateTime>
  </com.fanap.business.gl.valueobjects.CommissionGroupVO>
</list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode:1", DispatcherMessage.EndPointResponse.Replace("\"", ""));
        }

        [Fact]
        public async Task Mediator_InvalidData_Error()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""CommissionCode"": ""820"",
    ""GroupName"": ""کارمزد تکميل برات""
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<list>
  <com.fanap.business.gl.valueobjects.CommissionGroupVO>
    <rsCode>AC_126</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>کارمزدی با این کد در سیستم موجود نیست.</errorMessage>
    <responseTimeMillis>1451</responseTimeMillis>
    <requestDateTime>1400/04/16-15:06.15.071</requestDateTime>
    <responseDateTime>1400/04/16-15:06.16.522</responseDateTime>
  </com.fanap.business.gl.valueobjects.CommissionGroupVO>
  <com.fanap.business.gl.valueobjects.CommissionGroupVO>
    <rsCode>AC_127</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>گروه کارمزدی با این مشخصات در سیستم موجود نیست.</errorMessage>
    <responseTimeMillis>1451</responseTimeMillis>
    <requestDateTime>1400/04/16-15:06.15.071</requestDateTime>
    <responseDateTime>1400/04/16-15:06.16.522</responseDateTime>
  </com.fanap.business.gl.valueobjects.CommissionGroupVO>
</list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode:801", DispatcherMessage.EndPointResponse.Replace("\"", ""));
        }
    }
}
