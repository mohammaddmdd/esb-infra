using System;
using System.Collections.Generic;
using System.Text;
using UnitTest.Infrastructure;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.Core.GetCustomerAccountLightList
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.GetCustomerAccountLightList.Mediator>
    {
        [Fact]
        public async Task Mediator_HasNationalId_succeess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'CustomerId': '','NationalId': '10102946956'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.CustomerAccountsLightVO>
                      <accountLightList>
                        <com.fanap.business.deposit.service.valueobjects.AccountLightVO>
                          <accNum>1.31.10000002.5</accNum>
                          <iban>IR150570000103110000002005</iban>
                          <accountType>
                            <description>سپرده جاري-نزد ساير بانکهاي خارجي</description>
                            <code>31</code>
                          </accountType>
                          <createDate>1397/08/30</createDate>
                          <accountStatus>
                            <name>BLOCK</name>
                            <description>مسدود</description>
                            <code>1</code>
                          </accountStatus>
                          <lastChangeDate>1398/10/08-09:19.52.530</lastChangeDate>
                          <actualAmount>795123943156</actualAmount>
                          <availableAmount>0</availableAmount>
                          <besAmount>2110064495</besAmount>
                          <bedAmount>797234007651</bedAmount>
                          <blockAmount>0</blockAmount>
                          <blockDate>1399/04/05</blockDate>
                          <stampCount>0</stampCount>
                          <signCount>0</signCount>
                          <signDescription>توضيحات</signDescription>
                          <accountOwnershipType>
                            <name>LEGAL</name>
                            <description>حقوقی</description>
                            <code></code>
                          </accountOwnershipType>
                          <createBranchCode>1</createBranchCode>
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
                          <trusteeBranchCode></trusteeBranchCode>
                          <rsCode>-1</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues>
                            <entry>
                              <string>oldAccountTypeNumber</string>
                              <string></string>
                            </entry>
                          </otherValues>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>0</responseTimeMillis>
                          <requestId></requestId>
                        </com.fanap.business.deposit.service.valueobjects.AccountLightVO>
                        <com.fanap.business.deposit.service.valueobjects.AccountLightVO>
                          <accNum>117.7600.10000002.1</accNum>
                          <iban>IR530570011776010000002101</iban>
                          <accountType>
                            <description>سپرده بستانکاران موقت- کارت هاي خاص</description>
                            <code>7600</code>
                          </accountType>
                          <createDate>1397/08/30</createDate>
                          <accountStatus>
                            <name>NORMAL</name>
                            <description>فعال</description>
                            <code>0</code>
                          </accountStatus>
                          <lastChangeDate>1399/06/16-21:42.01.308</lastChangeDate>
                          <actualAmount>21396</actualAmount>
                          <availableAmount>21396</availableAmount>
                          <besAmount>41842</besAmount>
                          <bedAmount>20446</bedAmount>
                          <blockAmount>0</blockAmount>
                          <blockDate>1397/11/13</blockDate>
                          <stampCount>0</stampCount>
                          <signCount>0</signCount>
                          <signDescription>توضيحات</signDescription>
                          <accountOwnershipType>
                            <name>LEGAL</name>
                            <description>حقوقی</description>
                            <code></code>
                          </accountOwnershipType>
                          <createBranchCode>117</createBranchCode>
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
                          <trusteeBranchCode></trusteeBranchCode>
                          <rsCode>-1</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues>
                            <entry>
                              <string>oldAccountTypeNumber</string>
                              <string></string>
                            </entry>
                          </otherValues>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>0</responseTimeMillis>
                          <requestId></requestId>
                        </com.fanap.business.deposit.service.valueobjects.AccountLightVO>
                      </accountLightList>
                      <rsCode>DE_01</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage></errorMessage>
                      <responseTimeMillis>87641</responseTimeMillis>
                      <requestDateTime>1399/08/10-17:06.26.237</requestDateTime>
                      <responseDateTime>1399/08/10-17:07.53.878</responseDateTime>
                    </com.fanap.business.deposit.service.valueobjects.CustomerAccountsLightVO>
                    ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_BothEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'CustomerId': '','NationalId': ''}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }


    }
}
