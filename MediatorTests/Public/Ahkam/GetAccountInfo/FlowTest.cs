using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Ahkam.GetAccountInfo
{
    public class FlowTest : MediatorInitializer<global::Mediator.Ahkam.GetAccountInfo.Mediator>
    {
        [Fact]
        public async Task Mediator_SuccessfulResponse()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            { 
	            'DepositNumberOrIBAN':'1.120.10000002.1'
            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse =
                @"<com.fanap.business.deposit.service.valueobjects.AccountVO>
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
                      <lastChangeDate>1399/06/17-14:00.30.405</lastChangeDate>
                      <actualAmount>259743801738</actualAmount>
                      <availableAmount>259743801738</availableAmount>
                      <besAmount>1744740585190</besAmount>
                      <bedAmount>2004484386928</bedAmount>
                      <blockAmount>0</blockAmount>
                      <blockDate>1398/12/04</blockDate>
                      <stampCount>1</stampCount>
                      <signCount>1</signCount>
                      <signDescription>توضيحات</signDescription>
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
                          <nameDescPe>بانک پاسارگاد</nameDescPe>
                          <nationalId>10102946956</nationalId>
                          <postCode>1254896574</postCode>
                          <registerDate>1384/06/13</registerDate>
                          <registerNumber>254300</registerNumber>
                          <registerLocation>تهران</registerLocation>
                          <state>فعال</state>
                          <validateCustomer>NOTSENDED</validateCustomer>
                          <companyActivity>خيريه دهنده</companyActivity>
                          <companyType>aaaaaaخاصaaaaaaaaaaسهامی -:;null;null;null;#&amp;#034;[]{}“ssssssssss111111</companyType>
                          <cellphoneNo>24597777</cellphoneNo>
                          <email>bankpasargad@gmail.com</email>
                          <addressType>WORK</addressType>
                          <provinceCode>08</provinceCode>
                          <cityName>تهران</cityName>
                          <eparchyCode>10000</eparchyCode>
                          <cid>10000002</cid>
                          <approveDate>1399/07/06</approveDate>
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
                          <birthDate>1366/12/10</birthDate>
                          <customerId>100</customerId>
                          <deathStatus>ALIVE</deathStatus>
                          <degreeType>MA</degreeType>
                          <fatherName>احمد</fatherName>
                          <firstName>شيوا</firstName>
                          <genderType>FEMALE</genderType>
                          <identificationNumber>22222</identificationNumber>
                          <lastName>طالب زاده</lastName>
                          <marriageType>MARRIED</marriageType>
                          <nationalCode>0430508832</nationalCode>
                          <birthCertificateSerialNumber>ا23326598</birthCertificateSerialNumber>
                          <validateCustomer>NOTSENDED</validateCustomer>
                          <address>محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111</address>
                          <postCode>1111111111</postCode>
                          <cellphoneNo>02177885656</cellphoneNo>
                          <addressType>HOME</addressType>
                          <provinceCode>08</provinceCode>
                          <cityName>تهران</cityName>
                          <eparchyCode>10000</eparchyCode>
                          <serialNumber></serialNumber>
                          <seriNumber>ا23</seriNumber>
                          <cid>100</cid>
                          <approveDate>1399/07/06</approveDate>
                          <approveType>MANUALLY</approveType>
                          <createBranchCode>1</createBranchCode>
                          <createDate>1397/08/26</createDate>
                          <createTime>14:33:58.308</createTime>
                          <customerType>RealCustomer</customerType>
                          <cellphoneNumber>09019108977</cellphoneNumber>
                          <shahab></shahab>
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
                        <name>SEPERATELEY</name>
                        <description>منفردا</description>
                        <code>1</code>
                      </RightOfWithdrawalType>
                      <trusteeBranchCode></trusteeBranchCode>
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
                      <rsCode>DE_01</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues>
                        <entry>
                          <string>oldAccountTypeNumber</string>
                          <string></string>
                        </entry>
                      </otherValues>
                      <errorMessage></errorMessage>
                      <responseTimeMillis>6303</responseTimeMillis>
                      <requestDateTime>1399/07/06-20:56.19.714</requestDateTime>
                      <responseDateTime>1399/07/06-20:56.26.017</responseDateTime>
                    </com.fanap.business.deposit.service.valueobjects.AccountVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyDepositNumber_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            { 
	            'DepositNumberOrIBAN':''
            }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

    }
}
