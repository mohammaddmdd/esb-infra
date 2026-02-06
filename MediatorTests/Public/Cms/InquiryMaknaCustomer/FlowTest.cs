using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.InquiryMaknaCustomer
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.InquiryMaknaCustomer.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }

        [Fact]
        public async Task Mediator_IsSuccessWithLevel1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '', 'NationalId': '4270145013', 'ViewDetailType': '1'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.macna.MacnaEstelamCustomerInfoResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <macnaEstelamCustomerInfoVO>
    <firstName>سپيده</firstName>
    <lastName>صولتيان</lastName>
    <nationalCode>4270145013</nationalCode>
    <bankCreditStr>500,000,000</bankCreditStr>
    <iranCreditStr>100,000,000</iranCreditStr>
  </macnaEstelamCustomerInfoVO>
</com.fanap.ccms.valueobjects.service.response.macna.MacnaEstelamCustomerInfoResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsSuccessWithLevel2()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '', 'NationalId': '4270145013', 'ViewDetailType': '2'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.macna.MacnaEstelamCustomerInfoResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <macnaEstelamCustomerInfoVO>
    <firstName>سپيده</firstName>
    <lastName>صولتيان</lastName>
    <nationalCode>4270145013</nationalCode>
    <bankCreditStr>500,000,000</bankCreditStr>
    <iranCreditStr>100,000,000</iranCreditStr>
    <history>
      <com.fanap.ccms.valueobjects.maknawebservice.MaknaHistoryVO>
        <macnaCode>1126037411698</macnaCode>
        <issueDate>2014-07-23</issueDate>
        <updated>2014-07-23</updated>
        <pan>5022************1000</pan>
        <bankName>بانک تات</bankName>
        <stateDescription>فعال</stateDescription>
        <cardTypeDesc>کارت خريد اعتباري</cardTypeDesc>
      </com.fanap.ccms.valueobjects.maknawebservice.MaknaHistoryVO>
      <com.fanap.ccms.valueobjects.maknawebservice.MaknaHistoryVO>
        <macnaCode>1126037411698</macnaCode>
        <issueDate>2014-07-23</issueDate>
        <updated>2014-07-23</updated>
        <pan>5022************1000</pan>
        <bankName>بانک تات</bankName>
        <stateDescription>فعال</stateDescription>
        <cardTypeDesc>کارت خريد اعتباري</cardTypeDesc>
      </com.fanap.ccms.valueobjects.maknawebservice.MaknaHistoryVO>
    </history>
  </macnaEstelamCustomerInfoVO>
</com.fanap.ccms.valueobjects.service.response.macna.MacnaEstelamCustomerInfoResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsSuccessWithLevel3()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '', 'NationalId': '4270145013', 'ViewDetailType': '3'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.macna.MacnaEstelamCustomerInfoResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <macnaEstelamCustomerInfoVO>
    <firstName>سپيده</firstName>
    <lastName>صولتيان</lastName>
    <nationalCode>4270145013</nationalCode>
    <bankCreditStr>500,000,000</bankCreditStr>
    <iranCreditStr>100,000,000</iranCreditStr>
    <history>
      <com.fanap.ccms.valueobjects.maknawebservice.MaknaHistoryVO>
        <macnaCode>1126037411698</macnaCode>
        <issueDate>2014-07-23</issueDate>
        <updated>2014-07-23</updated>
        <pan>5022************1000</pan>
        <bankName>بانک تات</bankName>
        <stateDescription>فعال</stateDescription>
        <paymentDue>2014-07-23</paymentDue>
        <lineOfCreditStr>500,000,000</lineOfCreditStr>
        <usedCreditStr>300,000,000</usedCreditStr>
        <debitPurchaseStr>350,000,000</debitPurchaseStr>
        <debitInterestStr>25,000,000</debitInterestStr>
        <debitSuspendedStr>10,000,000</debitSuspendedStr>
        <debitPostponedStr>500,000</debitPostponedStr>
        <debitDoubtfulStr>30,000</debitDoubtfulStr>
        <debitPenaltyStr>70,000</debitPenaltyStr>
        <cardTypeDesc>کارت خريد اعتباري</cardTypeDesc>
      </com.fanap.ccms.valueobjects.maknawebservice.MaknaHistoryVO>
      <com.fanap.ccms.valueobjects.maknawebservice.MaknaHistoryVO>
        <macnaCode>1126037411698</macnaCode>
        <issueDate>2014-07-23</issueDate>
        <updated>2014-07-23</updated>
        <pan>5022************1000</pan>
        <bankName>بانک تات</bankName>
        <stateDescription>فعال</stateDescription>
        <paymentDue>2014-07-23</paymentDue>
        <lineOfCreditStr>500,000,000</lineOfCreditStr>
        <usedCreditStr>300,000,000</usedCreditStr>
        <debitPurchaseStr>350,000,000</debitPurchaseStr>
        <debitInterestStr>25,000,000</debitInterestStr>
        <debitSuspendedStr>10,000,000</debitSuspendedStr>
        <debitPostponedStr>500,000</debitPostponedStr>
        <debitDoubtfulStr>30,000</debitDoubtfulStr>
        <debitPenaltyStr></debitPenaltyStr>
        <cardTypeDesc>کارت خريد اعتباري</cardTypeDesc>
      </com.fanap.ccms.valueobjects.maknawebservice.MaknaHistoryVO>
    </history>
  </macnaEstelamCustomerInfoVO>
</com.fanap.ccms.valueobjects.service.response.macna.MacnaEstelamCustomerInfoResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsNotSuccessWithRsCode2317()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '', 'NationalId': '4270145013', 'ViewDetailType': '4'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.macna.MacnaEstelamCustomerInfoResponseVO>
  <rsCode>InvalidInputData</rsCode>
  <inputData>ViewDetailType</inputData>
  <message>نحوه نمایش جزئیات نامعتبر است</message>
  <coreRSCode></coreRSCode>
</com.fanap.ccms.valueobjects.service.response.macna.MacnaEstelamCustomerInfoResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :2317", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsNotSuccessWithRsCode1136()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '15002', 'NationalId': '4270145013', 'ViewDetailType': '1'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.macna.MacnaEstelamCustomerInfoResponseVO>
  <rsCode>InvalidInputData</rsCode>
  <inputData>General</inputData>
  <message>کد ملی و شماره مشتری همزمان قابل استفاده نیست</message>
  <coreRSCode></coreRSCode>
</com.fanap.ccms.valueobjects.service.response.macna.MacnaEstelamCustomerInfoResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1136", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
