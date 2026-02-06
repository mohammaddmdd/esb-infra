using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetCardAccountGroups
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.GetCardAccountGroups.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequest()
        {

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.cardaccountgroup.CardAccountGroupsResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <cardAccountGroups>
    <com.fanap.ccms.valueobjects.service.response.cardaccountgroup.CardAccountGroupVO>
      <id>4493</id>
      <code>1</code>
      <name>پرونده هاي اعتباري</name>
      <isActive>true</isActive>
      <forRegisterCardAccReqSvc>false</forRegisterCardAccReqSvc>
    </com.fanap.ccms.valueobjects.service.response.cardaccountgroup.CardAccountGroupVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccountgroup.CardAccountGroupVO>
      <id>10963</id>
      <code>2</code>
      <name>گروه مرابحه</name>
      <parentId>4493</parentId>
      <parentName>پرونده هاي اعتباري</parentName>
      <inheritedCreditProfileId>10203</inheritedCreditProfileId>
      <inheritedCreditProfileName>کارت اعتباري مرابحه</inheritedCreditProfileName>
      <inheritedDebtorProfileId>10299</inheritedDebtorProfileId>
      <inheritedDebtorProfileName>پروفايل بدهکاري کارت اعتباري مرابحه</inheritedDebtorProfileName>
      <inheritedFeeProfileId>10146</inheritedFeeProfileId>
      <inheritedFeeProfileName>پروفايل کارمزد مشتريان</inheritedFeeProfileName>
      <inheritedPaymentProfileId>10287</inheritedPaymentProfileId>
      <inheritedPaymentProfileName>پروفايل پرداخت عادي</inheritedPaymentProfileName>
      <inheritedInterestProfileId>10424</inheritedInterestProfileId>
      <inheritedInterestProfileName>پروفايل سود مرابحه روزشمار</inheritedInterestProfileName>
      <isActive>true</isActive>
      <forRegisterCardAccReqSvc>false</forRegisterCardAccReqSvc>
    </com.fanap.ccms.valueobjects.service.response.cardaccountgroup.CardAccountGroupVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccountgroup.CardAccountGroupVO>
      <id>10968</id>
      <code>3</code>
      <name>کارت اعتباري قرض الحسنه</name>
      <parentId>4493</parentId>
      <parentName>پرونده هاي اعتباري</parentName>
      <inheritedCreditProfileId>10218</inheritedCreditProfileId>
      <inheritedCreditProfileName>کارت اعتباري قرض الحسنه</inheritedCreditProfileName>
      <inheritedDebtorProfileId>614536</inheritedDebtorProfileId>
      <inheritedDebtorProfileName>پروفايل بدهکاري فاطمه</inheritedDebtorProfileName>
      <inheritedFeeProfileId>10146</inheritedFeeProfileId>
      <inheritedFeeProfileName>پروفايل کارمزد مشتريان</inheritedFeeProfileName>
      <inheritedPaymentProfileId>10287</inheritedPaymentProfileId>
      <inheritedPaymentProfileName>پروفايل پرداخت عادي</inheritedPaymentProfileName>
      <inheritedInterestProfileId>10408</inheritedInterestProfileId>
      <inheritedInterestProfileName>پروفايل کارمزد نقل به دوره بعد</inheritedInterestProfileName>
      <inheritedDefferedInterestProfileId>10408</inheritedDefferedInterestProfileId>
      <inheritedDefferedInterestProfileName>پروفايل کارمزد نقل به دوره بعد</inheritedDefferedInterestProfileName>
      <isActive>true</isActive>
      <forRegisterCardAccReqSvc>false</forRegisterCardAccReqSvc>
    </com.fanap.ccms.valueobjects.service.response.cardaccountgroup.CardAccountGroupVO>
     </cardAccountGroups>
</com.fanap.ccms.valueobjects.service.response.cardaccountgroup.CardAccountGroupsResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }  
            
        [Fact]
        public async Task Mediator_InvalidUsername()
        {
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();
            mediatorOptions["CMSHttpUsername"] = "99990010g";

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                        <rsCode>LoginFailed</rsCode>
                                                        <message>کلمه کاربري و يا رمز عبور صحيح نمي باشد</message>
                                                        <inputData>General</inputData>
                                                        <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1015", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidPassword()
        {
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();
            mediatorOptions["CMSHttpPassword"] = "salam1234g";

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                        <rsCode>LoginFailed</rsCode>
                                                        <message>کلمه کاربري و يا رمز عبور صحيح نمي باشد</message>
                                                        <inputData>General</inputData>
                                                        <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1015", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidServiceName()
        {
            DispatcherMessage.EndPointModel.QueryStrings["serviceName"] = "geCardAccountGroups";

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                        <rsCode>BusinessException</rsCode>
                                                        <message>اطلاعات ورودي صحيح نیست</message>
                                                        <inputData>General</inputData>
                                                        <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
