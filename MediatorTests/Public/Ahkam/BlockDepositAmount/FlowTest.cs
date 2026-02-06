using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Ahkam.BlockDepositAmount
{
    public class FlowTest : MediatorInitializer<global::Mediator.Ahkam.BlockDepositAmount.Mediator>
    {

        public Mediator.Ahkam.BlockDepositAmount.Start.Mediator Mediator1 => (Mediator.Ahkam.BlockDepositAmount.Start.Mediator)Activator.CreateInstance(typeof(Mediator.Ahkam.BlockDepositAmount.Start.Mediator));
        public Mediator.Ahkam.GetAccountInfo.Mediator Mediator2 => (Mediator.Ahkam.GetAccountInfo.Mediator)Activator.CreateInstance(typeof(Mediator.Ahkam.GetAccountInfo.Mediator));
        public Mediator.Core.SearchBlockAndUnblockLetter.Mediator MediatorSearchBlockAndUnblockLetter => (Mediator.Core.SearchBlockAndUnblockLetter.Mediator)Activator.CreateInstance(typeof(Mediator.Core.SearchBlockAndUnblockLetter.Mediator));

        [Fact]
        public async Task Mediator_SuccessfulResponse()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            { 
	            'Organization':1,
                'LetterNumber':'1234567890123456',
                'AccountNumber':'390570000112010000002001',
                'personType':2,
                'PersonCode':'61740239472',
                'BlockAmount':'1',
                'DueDate':'" + PersianDateTimeHelper.Now.ToString("yyyy/MM/dd") + "','IsReal':true}");
            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.AccountVO>
  <accNum>1.120.10000002.1</accNum>
  <iban>IR390570000112010000002001</iban>
  <accountType>
    <description>سپرده قرض الحسنه جاري نزد بانک مرکزي - ساتنا</description>
    <code>8745</code>
  </accountType>
  <createDate>1397/08/27</createDate>
  <accountStatus>
    <name>NORMAL</name>
    <description>فعال</description>
    <code>0</code>
  </accountStatus>
  <lastChangeDate>1400/04/04-15:47.57.945</lastChangeDate>
  <actualAmount>259743803041</actualAmount>
  <availableAmount>259743792831</availableAmount>
  <besAmount>1744740597525</besAmount>
  <bedAmount>2004484390356</bedAmount>
  <blockAmount>10210</blockAmount>
  <blockDate>1400/03/20</blockDate>
  <stampCount>0</stampCount>
  <signCount>0</signCount>
  <signDescription></signDescription>
  <accountOwnershipType>
    <name>LEGAL</name>
    <description>حقوقی</description>
    <code></code>
  </accountOwnershipType>
  <createBranchCode>1</createBranchCode>
  <customerList>
    <com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO>
      <address>آدرس - تهران - تهران - ميرداماد -   پلاک 12 -   طبقه 15 -   واحد 58</address>
      <customerId>10000002</customerId>
      <nameDescPe>س پاباگاناارانک</nameDescPe>
      <nationalId>61740239472</nationalId>
      <postCode>1254896574</postCode>
      <registerDate>1384/06/13</registerDate>
      <registerNumber>254301</registerNumber>
      <registerLocation>تهران</registerLocation>
      <state>فعال</state>
      <validateCustomer>NOTSENDED</validateCustomer>
      <companyActivity>خيريه دهنده</companyActivity>
      <companyType>aaaaaaخاصaaaaaaaaaaسهامی -:;null;null;null;#&amp;#034;[]{}“ssssssssss111111</companyType>
      <cellphoneNo>24597777</cellphoneNo>
      <email>bankpasargad@gmail.com</email>
      <addressType>OTHER</addressType>
      <provinceCode>08</provinceCode>
      <cityName>تهران</cityName>
      <eparchyCode>99999</eparchyCode>
      <cid>10000002</cid>
      <approveDate>1400/04/21</approveDate>
      <approveType>MANUALLY</approveType>
      <createBranchCode>1</createBranchCode>
      <createDate>1399/01/25</createDate>
      <createTime>01:20:41.760</createTime>
      <customerType>LegalCustomer</customerType>
      <cellphoneNumber>09193162907</cellphoneNumber>
      <shahab>2000010102946952</shahab>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO>
    <com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO>
      <birthCityCode>94000</birthCityCode>
      <birthCityName>بابل</birthCityName>
      <birthDate>1380/12/10</birthDate>
      <customerId>100</customerId>
      <deathStatus>DEAD</deathStatus>
      <degreeType>MA</degreeType>
      <fatherName>مدحا</fatherName>
      <firstName>شيوا</firstName>
      <genderType>FEMALE</genderType>
      <identificationNumber>22222</identificationNumber>
      <lastName>دهاطلبازا</lastName>
      <marriageType>OTHER</marriageType>
      <nationalCode>0430508832</nationalCode>
      <birthCertificateSerialNumber>ا23326598</birthCertificateSerialNumber>
      <validateCustomer>NOTSENDED</validateCustomer>
      <address>محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111</address>
      <postCode>1111111111</postCode>
      <cellphoneNo>02177885656</cellphoneNo>
      <addressType>HOME</addressType>
      <provinceCode>08</provinceCode>
      <cityName>تهران</cityName>
      <eparchyCode>99999</eparchyCode>
      <serialNumber>326598</serialNumber>
      <seriNumber>ا23</seriNumber>
      <isSecondary>false</isSecondary>
      <cid>100</cid>
      <approveDate>1400/04/21</approveDate>
      <approveType>MANUALLY</approveType>
      <createBranchCode>1</createBranchCode>
      <createDate>1397/08/26</createDate>
      <createTime>14:33:58.308</createTime>
      <customerType>RealCustomer</customerType>
      <cellphoneNumber>09019108977</cellphoneNumber>
      <shahab>11111</shahab>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO>
  </customerList>
  <AccountHaveSupportType>
    <name>HAVE_NOT_SUPPORT</name>
    <description>حساب پشتیبان ندارد</description>
    <code>0</code>
  </AccountHaveSupportType>
  <RightOfWithdrawalType>
    <name>NO_VALUE</name>
    <description>بدون مقدار</description>
    <code>0</code>
  </RightOfWithdrawalType>
  <trusteeBranchCode>201</trusteeBranchCode>
  <customerPortionVOList>
    <com.fanap.business.deposit.service.valueobjects.CustomerPortionVO>
      <customerNumber>10000002</customerNumber>
      <portion>99</portion>
    </com.fanap.business.deposit.service.valueobjects.CustomerPortionVO>
    <com.fanap.business.deposit.service.valueobjects.CustomerPortionVO>
      <customerNumber>100</customerNumber>
      <portion>1</portion>
    </com.fanap.business.deposit.service.valueobjects.CustomerPortionVO>
  </customerPortionVOList>
  <isRial>true</isRial>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues>
    <entry>
      <string>oldAccountTypeNumber</string>
      <string></string>
    </entry>
  </otherValues>
  <errorMessage></errorMessage>
  <responseTimeMillis>24601</responseTimeMillis>
  <requestDateTime>1400/04/21-12:04.22.023</requestDateTime>
  <responseDateTime>1400/04/21-12:04.46.624</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.AccountVO>";
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.SetExtraValue("IsRial", true);
            await MediatorSearchBlockAndUnblockLetter.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.BlockLetterReturnVO>
  <blockLetters>
    <com.fanap.business.deposit.service.valueobjects.BlockLetterVO>
      <operationName>رفع انسداد موجودی </operationName>
      <branchCode>100</branchCode>
      <letterIdentifier>18849109301</letterIdentifier>
      <receiptDate>1399/11/07</receiptDate>
      <title>JudiciaryAccountUnBlock</title>
      <number>1878871</number>
      <date>1399/11/07</date>
      <deadline>1399/11/08</deadline>
      <causeCode>judicialOrder</causeCode>
      <causeValue>دستور مقام قضایی</causeValue>
      <blockOrUnblockPassword>f899139df5e1059396431415e770c6dd</blockOrUnblockPassword>
      <swiftCode>IRR</swiftCode>
      <amount>1</amount>
    </com.fanap.business.deposit.service.valueobjects.BlockLetterVO>
    <com.fanap.business.deposit.service.valueobjects.BlockLetterVO>
      <operationName>انسداد قسمتی از موجودی</operationName>
      <branchCode>100</branchCode>
      <letterIdentifier>18848267411</letterIdentifier>
      <receiptDate>1399/11/04</receiptDate>
      <title>JudiciaryAccountBlock</title>
      <number>182121</number>
      <date>1399/11/04</date>
      <deadline>1399/11/22</deadline>
      <causeCode>judicialOrder</causeCode>
      <causeValue>دستور مقام قضایی</causeValue>
      <blockOrUnblockPassword>f899139df5e1059396431415e770c6dd</blockOrUnblockPassword>
      <swiftCode>IRR</swiftCode>
      <amount>2000</amount>
    </com.fanap.business.deposit.service.valueobjects.BlockLetterVO>
    <com.fanap.business.deposit.service.valueobjects.BlockLetterVO>
      <operationName>رفع انسداد موجودی </operationName>
      <branchCode>100</branchCode>
      <letterIdentifier>18820643116</letterIdentifier>
      <receiptDate>1399/08/30</receiptDate>
      <title>JudiciaryAccountUnBlock</title>
      <number>0123456789987654</number>
      <date>1399/08/30</date>
      <deadline>1399/09/01</deadline>
      <causeCode>judicialOrder</causeCode>
      <causeValue>دستور مقام قضایی</causeValue>
      <blockOrUnblockPassword>f899139df5e1059396431415e770c6dd</blockOrUnblockPassword>
      <swiftCode>IRR</swiftCode>
      <amount>4</amount>
    </com.fanap.business.deposit.service.valueobjects.BlockLetterVO>
      <operationName>رفع انسداد موجودی </operationName>
      <branchCode>100</branchCode>
      <letterIdentifier>18820638494</letterIdentifier>
      <receiptDate>1399/08/30</receiptDate>
      <title>JudiciaryAccountUnBlock</title>
      <number>0123456789987654</number>
      <date>1399/08/30</date>
      <deadline>1399/09/01</deadline>
      <causeCode>judicialOrder</causeCode>
      <causeValue>دستور مقام قضایی</causeValue>
      <blockOrUnblockPassword>f899139df5e1059396431415e770c6dd</blockOrUnblockPassword>
      <swiftCode>IRR</swiftCode>
      <amount>4</amount>
    </com.fanap.business.deposit.service.valueobjects.BlockLetterVO>
  </blockLetters>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>2621</responseTimeMillis>
  <requestDateTime>1400/04/21-12:07.09.442</requestDateTime>
  <responseDateTime>1400/04/21-12:07.12.063</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.BlockLetterReturnVO>";
            await MediatorSearchBlockAndUnblockLetter.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>DE_01</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues>
                        <entry>
                          <string>blockOrUnBlockLetterId</string>
                          <string>18807219078</string>
                        </entry>
                      </otherValues>
                      <errorMessage></errorMessage>
                      <responseTimeMillis>10296</responseTimeMillis>
                      <requestDateTime>1399/08/03-14:48.11.328</requestDateTime>
                      <responseDateTime>1399/08/03-14:48.21.624</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";

            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new DepositStateChangesTransaction() });
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(string.IsNullOrEmpty(DispatcherMessage.EndPointResponse));
        }

        [Fact]
        public async Task Mediator_EmptyAccountNumber_Error()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            { 
	            'Organization':1,
                'LetterNumber':'1234567890123456',
                'AccountNumber':'',
                'personType':2,
                'PersonCode':'10102946956',
                'BlockAmount':'1',
                'DueDate':'1399/10/02',
                'IsReal':true
            }");

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :3", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_EmptyLetterNumber_Error()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            { 
	            'Organization':1,
                'LetterNumber':'',
                'AccountNumber':'390570000112010000002001',
                'personType':2,
                'PersonCode':'10102946956',
                'BlockAmount':'1',
                'DueDate':'1399/10/02',
                'IsReal':false
            }");

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :2", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_InvalidOrganization_Error()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            { 
	            'Organization':3,
                'LetterNumber':'1234567890123456',
                'AccountNumber':'390570000112010000002001',
                'personType':2,
                'PersonCode':'10102946956',
                'BlockAmount':'1',
                'DueDate':'1399/10/02',
                'IsReal':false
            }");

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_InvalidPersonType_Error()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            { 
	            'Organization':1,
                'LetterNumber':'1234567890123456',
                'AccountNumber':'390570000112010000002001',
                'PersonType':14,
                'PersonCode':'10102946956',
                'BlockAmount':'1',
                'DueDate':'1399/10/02',
                'IsReal':false
            }");

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :16", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_InvalidPersonCode_Error()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            { 
	            'Organization':1,
                'LetterNumber':'1234567890123456',
                'AccountNumber':'390570000112010000002001',
                'personType':1,
                'PersonCode':'1010294695',
                'BlockAmount':'1',
                'DueDate':'1399/10/02',
                'IsReal':false
            }");

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :10", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }


        [Fact]
        public async Task Mediator_InvalidBlockAmount_Error()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            { 
	            'Organization':1,
                'LetterNumber':'1234567890123456',
                'AccountNumber':'390570000112010000002001',
                'personType':2,
                'PersonCode':'10102946956',
                'BlockAmount':'-1',
                'DueDate':'1399/10/02',
                'IsReal':true
            }");

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :8", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_InvalidDueDate_Error()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            { 
	            'Organization':1,
                'LetterNumber':'1234567890123456',
                'AccountNumber':'390570000112010000002001',
                'personType':2,
                'PersonCode':'10102946956',
                'BlockAmount':'4',
                'DueDate':'1399/12/32',
                'IsReal':true
            }");

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :9", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

    }
}
