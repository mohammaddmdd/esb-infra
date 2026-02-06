using System;
using System.Collections.Generic;
using System.Text;
using UnitTest.Infrastructure;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.Core.LimitGetCustomerAccountList
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.LimitGetCustomerAccountList.Start.Mediator>
    {
        public Mediator.Core.GetCustomerAccountLightList.Mediator Mediator1 =>
           (Mediator.Core.GetCustomerAccountLightList.Mediator)Activator.CreateInstance(typeof(Mediator.Core.GetCustomerAccountLightList.Mediator));

        public Mediator.Core.LimitGetCustomerAccountList.End.Mediator Mediator2 =>
          (Mediator.Core.LimitGetCustomerAccountList.End.Mediator)Activator.CreateInstance(typeof(Mediator.Core.LimitGetCustomerAccountList.End.Mediator));


        [Fact]
        public async Task Mediator_NationalId_succeess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'NationalId': '10102946956'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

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
                              <responseTimeMillis>68156</responseTimeMillis>
                              <requestDateTime>1399/08/06-16:30.45.501</requestDateTime>
                              <responseDateTime>1399/08/06-16:31.53.657</responseDateTime>
                            </com.fanap.business.deposit.service.valueobjects.CustomerAccountsLightVO>
                    ";
            await Mediator1.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_NationalId_NotExist()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'NationalId': '101029469561'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.CustomerAccountsLightVO>
                          <rsCode>DE_218</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage>مشتری با کد ملی / شناسه ملی / شماره فراگیر  101029469561 در سیستم تعریف نشده است ، لطفا نسبت به تعریف مشتری اقدامات لازم را مبذول دارید.</errorMessage>
                          <responseTimeMillis>7238</responseTimeMillis>
                          <requestDateTime>1399/08/14-15:34.33.487</requestDateTime>
                          <responseDateTime>1399/08/14-15:34.40.725</responseDateTime>
                        </com.fanap.business.deposit.service.valueobjects.CustomerAccountsLightVO>";
            await Mediator1.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_BothEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'NationalId': ''}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }


    }
}
