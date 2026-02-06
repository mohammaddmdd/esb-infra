using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetCustomerShahabId
{
    public class FlowTest : MediatorInitializer<Mediator.Core.GetCustomerShahabId.Start.Mediator>
    {
        public Mediator.Core.GetCustomerNumberByNationalId.Mediator Mediator1 =>
            (Mediator.Core.GetCustomerNumberByNationalId.Mediator)Activator.CreateInstance(typeof(Mediator.Core.GetCustomerNumberByNationalId.Mediator));

        public Mediator.SearchCustomerByNumber.Mediator Mediator2 =>
            (Mediator.SearchCustomerByNumber.Mediator)Activator.CreateInstance(typeof(Mediator.SearchCustomerByNumber.Mediator));

        public Mediator.Core.GetCustomerShahabId.End.Mediator MediatorEnd =>
            (Mediator.Core.GetCustomerShahabId.End.Mediator)Activator.CreateInstance(typeof(Mediator.Core.GetCustomerShahabId.End.Mediator));

        [Fact]
        public async Task Mediator_IsSuccessWithNationalId()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '', 'NationalId': '0068505426'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues>
    <entry>
      <string>customerNumber</string>
      <string>10094</string>
    </entry>
  </otherValues>
  <errorMessage></errorMessage>
  <responseTimeMillis>10017</responseTimeMillis>
  <requestDateTime>1399/10/20-17:44.27.254</requestDateTime>
  <responseDateTime>1399/10/20-17:44.37.271</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator1.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class='com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO'>
    <address>محل کارخانه - آذربايجان شرقي - تبريز - نام خيابان اصلي/ روستاآرژانتين - نام خيابان فرعي و کوچهخيابان -   پلاک 10000000000000000000000000000000000000000000000000000000000000000522222225555555555 -   طبقه 4 -   واحد 1</address>
    <customerId>10017</customerId>
    <nameDescPe>بازرگاني اميران رادمان خليج فاراس</nameDescPe>
    <nationalId>0068505426</nationalId>
    <postCode>1917985353</postCode>
    <registerDate>1394/07/26</registerDate>
    <registerNumber>56107</registerNumber>
    <registerLocation>بابل</registerLocation>
    <state>فعال</state>
    <validateCustomer>NOTSENDED</validateCustomer>
    <cellphoneNo>02122822705</cellphoneNo>
    <email>m@yahoo.com</email>
    <addressType>WORK</addressType>
    <provinceCode>02</provinceCode>
    <cityName>تبريز</cityName>
    <eparchyCode>45000</eparchyCode>
    <cid>10017</cid>
    <approveDate>1399/08/24</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>1</createBranchCode>
    <createDate>1397/08/23</createDate>
    <createTime>15:16:42.915</createTime>
    <customerType>LegalCustomer</customerType>
    <cellphoneNumber>09134800784</cellphoneNumber>
    <shahab>121212121212</shahab>
    <rsCode>-1</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>0</responseTimeMillis>
    <requestId></requestId>
  </searchCustomerVOs>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3338</responseTimeMillis>
  <requestDateTime>1399/08/24-15:35.33.539</requestDateTime>
  <responseDateTime>1399/08/24-15:35.36.877</responseDateTime>
</com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsSuccessWithCustomerNumber()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '10094', 'NationalId': ''}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class='com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO'>
    <address>محل کارخانه - آذربايجان شرقي - تبريز - نام خيابان اصلي/ روستاآرژانتين - نام خيابان فرعي و کوچهخيابان -   پلاک 10000000000000000000000000000000000000000000000000000000000000000522222225555555555 -   طبقه 4 -   واحد 1</address>
    <customerId>10017</customerId>
    <nameDescPe>بازرگاني اميران رادمان خليج فاراس</nameDescPe>
    <nationalId>12345678910</nationalId>
    <postCode>1917985353</postCode>
    <registerDate>1394/07/26</registerDate>
    <registerNumber>56107</registerNumber>
    <registerLocation>بابل</registerLocation>
    <state>فعال</state>
    <validateCustomer>NOTSENDED</validateCustomer>
    <cellphoneNo>02122822705</cellphoneNo>
    <email>m@yahoo.com</email>
    <addressType>WORK</addressType>
    <provinceCode>02</provinceCode>
    <cityName>تبريز</cityName>
    <eparchyCode>45000</eparchyCode>
    <cid>10017</cid>
    <approveDate>1399/08/24</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>1</createBranchCode>
    <createDate>1397/08/23</createDate>
    <createTime>15:16:42.915</createTime>
    <customerType>LegalCustomer</customerType>
    <cellphoneNumber>09134800784</cellphoneNumber>
    <shahab>121212121212</shahab>
    <rsCode>-1</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>0</responseTimeMillis>
    <requestId></requestId>
  </searchCustomerVOs>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3338</responseTimeMillis>
  <requestDateTime>1399/08/24-15:35.33.539</requestDateTime>
  <responseDateTime>1399/08/24-15:35.36.877</responseDateTime>
</com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsSuccessButShahabCodeIsEmpty()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '10094', 'NationalId': ''}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class='com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO'>
    <address>محل کارخانه - آذربايجان شرقي - تبريز - نام خيابان اصلي/ روستاآرژانتين - نام خيابان فرعي و کوچهخيابان -   پلاک 10000000000000000000000000000000000000000000000000000000000000000522222225555555555 -   طبقه 4 -   واحد 1</address>
    <customerId>10017</customerId>
    <nameDescPe>بازرگاني اميران رادمان خليج فاراس</nameDescPe>
    <nationalId>12345678910</nationalId>
    <postCode>1917985353</postCode>
    <registerDate>1394/07/26</registerDate>
    <registerNumber>56107</registerNumber>
    <registerLocation>بابل</registerLocation>
    <state>فعال</state>
    <validateCustomer>NOTSENDED</validateCustomer>
    <cellphoneNo>02122822705</cellphoneNo>
    <email>m@yahoo.com</email>
    <addressType>WORK</addressType>
    <provinceCode>02</provinceCode>
    <cityName>تبريز</cityName>
    <eparchyCode>45000</eparchyCode>
    <cid>10017</cid>
    <approveDate>1399/08/24</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>1</createBranchCode>
    <createDate>1397/08/23</createDate>
    <createTime>15:16:42.915</createTime>
    <customerType>LegalCustomer</customerType>
    <cellphoneNumber>09134800784</cellphoneNumber>
    <shahab></shahab>
    <rsCode>-1</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>0</responseTimeMillis>
    <requestId></requestId>
  </searchCustomerVOs>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3338</responseTimeMillis>
  <requestDateTime>1399/08/24-15:35.33.539</requestDateTime>
  <responseDateTime>1399/08/24-15:35.36.877</responseDateTime>
</com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2315", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsNotSuccessRsCode1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '', 'NationalId': ''}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsNotSuccessIfNationalIdNotMatch()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '10094', 'NationalId': '12345678910'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues>
    <entry>
      <string>customerNumber</string>
      <string>10094</string>
    </entry>
  </otherValues>
  <errorMessage></errorMessage>
  <responseTimeMillis>10017</responseTimeMillis>
  <requestDateTime>1399/10/20-17:44.27.254</requestDateTime>
  <responseDateTime>1399/10/20-17:44.37.271</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator1.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class='com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO'>
    <address>محل کارخانه - آذربايجان شرقي - تبريز - نام خيابان اصلي/ روستاآرژانتين - نام خيابان فرعي و کوچهخيابان -   پلاک 10000000000000000000000000000000000000000000000000000000000000000522222225555555555 -   طبقه 4 -   واحد 1</address>
    <customerId>10094</customerId>
    <nameDescPe>بازرگاني اميران رادمان خليج فاراس</nameDescPe>
    <nationalId>1234567891</nationalId>
    <postCode>1917985353</postCode>
    <registerDate>1394/07/26</registerDate>
    <registerNumber>56107</registerNumber>
    <registerLocation>بابل</registerLocation>
    <state>فعال</state>
    <validateCustomer>NOTSENDED</validateCustomer>
    <cellphoneNo>02122822705</cellphoneNo>
    <email>m@yahoo.com</email>
    <addressType>WORK</addressType>
    <provinceCode>02</provinceCode>
    <cityName>تبريز</cityName>
    <eparchyCode>45000</eparchyCode>
    <cid>10017</cid>
    <approveDate>1399/08/24</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>1</createBranchCode>
    <createDate>1397/08/23</createDate>
    <createTime>15:16:42.915</createTime>
    <customerType>LegalCustomer</customerType>
    <cellphoneNumber>09134800784</cellphoneNumber>
    <shahab>121212121212</shahab>
    <rsCode>-1</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>0</responseTimeMillis>
    <requestId></requestId>
  </searchCustomerVOs>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3338</responseTimeMillis>
  <requestDateTime>1399/08/24-15:35.33.539</requestDateTime>
  <responseDateTime>1399/08/24-15:35.36.877</responseDateTime>
</com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1736", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsSuccessIfNationalIdMatch()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '10017', 'NationalId': '12345678910'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues>
    <entry>
      <string>customerNumber</string>
      <string>10017</string>
    </entry>
  </otherValues>
  <errorMessage></errorMessage>
  <responseTimeMillis>10017</responseTimeMillis>
  <requestDateTime>1399/10/20-17:44.27.254</requestDateTime>
  <responseDateTime>1399/10/20-17:44.37.271</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator1.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class='com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO'>
    <address>محل کارخانه - آذربايجان شرقي - تبريز - نام خيابان اصلي/ روستاآرژانتين - نام خيابان فرعي و کوچهخيابان -   پلاک 10000000000000000000000000000000000000000000000000000000000000000522222225555555555 -   طبقه 4 -   واحد 1</address>
    <customerId>10017</customerId>
    <nameDescPe>بازرگاني اميران رادمان خليج فاراس</nameDescPe>
    <nationalId>12345678910</nationalId>
    <postCode>1917985353</postCode>
    <registerDate>1394/07/26</registerDate>
    <registerNumber>56107</registerNumber>
    <registerLocation>بابل</registerLocation>
    <state>فعال</state>
    <validateCustomer>NOTSENDED</validateCustomer>
    <cellphoneNo>02122822705</cellphoneNo>
    <email>m@yahoo.com</email>
    <addressType>WORK</addressType>
    <provinceCode>02</provinceCode>
    <cityName>تبريز</cityName>
    <eparchyCode>45000</eparchyCode>
    <cid>10017</cid>
    <approveDate>1399/08/24</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>1</createBranchCode>
    <createDate>1397/08/23</createDate>
    <createTime>15:16:42.915</createTime>
    <customerType>LegalCustomer</customerType>
    <cellphoneNumber>09134800784</cellphoneNumber>
    <shahab>121212121212</shahab>
    <rsCode>-1</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>0</responseTimeMillis>
    <requestId></requestId>
  </searchCustomerVOs>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3338</responseTimeMillis>
  <requestDateTime>1399/08/24-15:35.33.539</requestDateTime>
  <responseDateTime>1399/08/24-15:35.36.877</responseDateTime>
</com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
