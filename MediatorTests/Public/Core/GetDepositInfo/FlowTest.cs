using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetDepositInfo
{
    public class FlowTest : MediatorInitializer<Mediator.Core.GetDepositInfo.Mediator>
    {
        [Fact]
        public async Task Mediator_validDepositNumber_Successful()
        {
            DispatcherMessage.SetExtraValue("DepositNumber", "1.1051.13542.7");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo>
                          <currencyVOs>
                            <com.fanap.business.deposit.service.valueobjects.CurrencyVO>
                              <currencyName>ريال</currencyName>
                              <currencyISOCode>364</currencyISOCode>
                              <currencySwiftCode>IRR</currencySwiftCode>
                            </com.fanap.business.deposit.service.valueobjects.CurrencyVO>
                          </currencyVOs>
                          <depositName>سپرده حقيقي سرمايه گذاري كوتاه مدت-1051 ريالی حميده اردستاني</depositName>
                          <depositNumber>1.1051.13542.7</depositNumber>
                          <depositType>
                            <number>1051</number>
                            <title>سرمايه گذاري كوتاه مدت-تست شيما-1051</title>
                            <depositTypeKind>4</depositTypeKind>
                            <isSpecial>false</isSpecial>
                            <withdrawRight>true</withdrawRight>
                            <depositRight>true</depositRight>
                            <canOverWithdraw>false</canOverWithdraw>
                            <hasSupporter>false</hasSupporter>
                            <canOpenDeposit>true</canOpenDeposit>
                            <isExternal>false</isExternal>
                            <parentNumber></parentNumber>
                            <rsCode>-1</rsCode>
                            <transactionCode>-1</transactionCode>
                            <otherValues/>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>0</responseTimeMillis>
                            <requestId></requestId>
                          </depositType>
                          <customerRelationInfos>
                            <com.fanap.business.deposit.service.valueobjects.CustomerRelationInfoVO>
                              <customerName>حميده اردستاني</customerName>
                              <customerNumber>13542</customerNumber>
                              <portion>100</portion>
                              <type>صاحب سپرده و امضاء</type>
                              <typeCode>depositOwnerAndSignerRelationType</typeCode>
                              <signType>ثابت</signType>
                            </com.fanap.business.deposit.service.valueobjects.CustomerRelationInfoVO>
                          </customerRelationInfos>
                          <withdrawTools>
                            <com.fanap.domain.shared.CategoryElement>
                              <value>دستور پرداخت</value>
                              <id>0</id>
                              <version>0</version>
                            </com.fanap.domain.shared.CategoryElement>
                            <com.fanap.domain.shared.CategoryElement>
                              <value>کارت</value>
                              <id>0</id>
                              <version>0</version>
                            </com.fanap.domain.shared.CategoryElement>
                          </withdrawTools>
                          <withdrawToolsElements>
                            <com.fanap.domain.shared.ConstantCategoryElement>
                              <code>orderedPaymentTool</code>
                              <value>دستور پرداخت</value>
                              <id>0</id>
                              <version>0</version>
                            </com.fanap.domain.shared.ConstantCategoryElement>
                            <com.fanap.domain.shared.ConstantCategoryElement>
                              <code>cardTool</code>
                              <value>کارت</value>
                              <id>0</id>
                              <version>0</version>
                            </com.fanap.domain.shared.ConstantCategoryElement>
                          </withdrawToolsElements>
                          <rsCode>DE_01</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues>
                            <entry>
                              <string>depositOpeningDate</string>
                              <string>1399/02/13</string>
                            </entry>
                            <entry>
                              <string>depositIsReal</string>
                              <string>true</string>
                            </entry>
                            <entry>
                              <string>depositSerialNumber</string>
                              <string>7</string>
                            </entry>
                            <entry>
                              <string>depositBranchCode</string>
                              <string>1</string>
                            </entry>
                            <entry>
                              <string>iban</string>
                              <string>IR580570000110500013542207</string>
                            </entry>
                            <entry>
                              <string>mainCustomerNumber</string>
                              <string>13542</string>
                            </entry>
                            <entry>
                              <string>fullHolderCustomerNumber</string>
                              <string>13542</string>
                            </entry>
                          </otherValues>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>23759</responseTimeMillis>
                          <requestDateTime>1399/04/28-18:17.35.225</requestDateTime>
                          <responseDateTime>1399/04/28-18:17.58.984</responseDateTime>
                        </com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyDepositNumber_ThrowException()
        {
            DispatcherMessage.SetExtraValue("DepositNumber", "");
            await Assert.ThrowsAsync<MediatorException>(async () =>
             {
                 await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

             });
        }
        [Fact]
        public async Task Mediator_InvalidDepositNumber_Unccessful()
        {
            DispatcherMessage.SetExtraValue("DepositNumber", "1.1051.13542.89");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo>
                          <depositNumber>1.1051.13542.89</depositNumber>
                          <errorMessage>سپرده ای با شماره 1.1051.13542.89 وجود ندارد.</errorMessage>
                          <rsCode>DE_06</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage defined-in=""com.fanap.business.deposit.valueobjects.GeneralVO""></errorMessage>
                          < responseTimeMillis > 21450 </ responseTimeMillis >
                          < requestDateTime > 1399 / 04 / 28 - 18:34.24.717 </ requestDateTime          
                                   < responseDateTime > 1399 / 04 / 28 - 18:34.46.167 </ responseDateTime >
                                          </ com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo >";


            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task Mediator_ValidDepositNumber_successfulWhithoutSomeFields()
        {
            DispatcherMessage.SetExtraValue("DepositNumber", "1.1051.13542.7");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo>
                          <currencyVOs>
                            <com.fanap.business.deposit.service.valueobjects.CurrencyVO>
                              <currencyName>ريال</currencyName>
                              <currencyISOCode>364</currencyISOCode>
                              <currencySwiftCode>IRR</currencySwiftCode>
                            </com.fanap.business.deposit.service.valueobjects.CurrencyVO>
                          </currencyVOs>
                          <depositName>سپرده حقيقي سرمايه گذاري كوتاه مدت-1051 ريالی حميده اردستاني</depositName>
                          <depositNumber>1.1051.13542.7</depositNumber>
                          <depositType>
                            <number>1051</number>
                            <title>سرمايه گذاري كوتاه مدت-تست شيما-1051</title>
                            <depositTypeKind>4</depositTypeKind>
                            <isSpecial>false</isSpecial>
                            <withdrawRight>true</withdrawRight>
                            <depositRight>true</depositRight>
                            <canOverWithdraw>false</canOverWithdraw>
                            <hasSupporter>false</hasSupporter>
                            <canOpenDeposit>true</canOpenDeposit>
                            <isExternal>false</isExternal>
                            <parentNumber></parentNumber>
                            <rsCode>-1</rsCode>
                            <transactionCode>-1</transactionCode>
                            <otherValues/>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>0</responseTimeMillis>
                            <requestId></requestId>
                          </depositType>
                          <customerRelationInfos>
                            <com.fanap.business.deposit.service.valueobjects.CustomerRelationInfoVO>
                              <customerName>حميده اردستاني</customerName>
                              <customerNumber>13542</customerNumber>
                              <portion>100</portion>
                              <type>صاحب سپرده و امضاء</type>
                              <typeCode>depositOwnerAndSignerRelationType</typeCode>
                              <signType>ثابت</signType>
                            </com.fanap.business.deposit.service.valueobjects.CustomerRelationInfoVO>
                          </customerRelationInfos>
                          <withdrawTools>
                            <com.fanap.domain.shared.CategoryElement>
                              <value>دستور پرداخت</value>
                              <id>0</id>
                              <version>0</version>
                            </com.fanap.domain.shared.CategoryElement>
                            <com.fanap.domain.shared.CategoryElement>
                              <value>کارت</value>
                              <id>0</id>
                              <version>0</version>
                            </com.fanap.domain.shared.CategoryElement>
                          </withdrawTools>
                          <withdrawToolsElements>
                            <com.fanap.domain.shared.ConstantCategoryElement>
                              <code>orderedPaymentTool</code>
                              <value>دستور پرداخت</value>
                              <id>0</id>
                              <version>0</version>
                            </com.fanap.domain.shared.ConstantCategoryElement>
                            <com.fanap.domain.shared.ConstantCategoryElement>
                              <code>cardTool</code>
                              <value>کارت</value>
                              <id>0</id>
                              <version>0</version>
                            </com.fanap.domain.shared.ConstantCategoryElement>
                          </withdrawToolsElements>
                          <rsCode>DE_01</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues>
                            <entry>
                              <string>depositIsReal</string>
                              <string>true</string>
                            </entry>
                            <entry>
                              <string>depositBranchCode</string>
                              <string>1</string>
                            </entry>
                            <entry>
                              <string>iban</string>
                              <string>IR580570000110500013542207</string>
                            </entry>
                            <entry>
                              <string>mainCustomerNumber</string>
                              <string>13542</string>
                            </entry>
                            <entry>
                              <string>fullHolderCustomerNumber</string>
                              <string>13542</string>
                            </entry>
                          </otherValues>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>23759</responseTimeMillis>
                          <requestDateTime>1399/04/28-18:17.35.225</requestDateTime>
                          <responseDateTime>1399/04/28-18:17.58.984</responseDateTime>
                        </com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("DepositSerialNumber :  ,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_ValidDepositNUmber_IbanNullField()
        {
            DispatcherMessage.SetExtraValue("DepositNumber", "1.1051.13542.7");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo>
                          <currencyVOs>
                            <com.fanap.business.deposit.service.valueobjects.CurrencyVO>
                              <currencyName>ريال</currencyName>
                              <currencyISOCode>364</currencyISOCode>
                              <currencySwiftCode>IRR</currencySwiftCode>
                            </com.fanap.business.deposit.service.valueobjects.CurrencyVO>
                          </currencyVOs>
                          <depositName>سپرده حقيقي سرمايه گذاري كوتاه مدت-1051 ريالی حميده اردستاني</depositName>
                          <depositNumber>1.1051.13542.7</depositNumber>
                          <depositType>
                            <number>1051</number>
                            <title>سرمايه گذاري كوتاه مدت-تست شيما-1051</title>
                            <depositTypeKind>4</depositTypeKind>
                            <isSpecial>false</isSpecial>
                            <withdrawRight>true</withdrawRight>
                            <depositRight>true</depositRight>
                            <canOverWithdraw>false</canOverWithdraw>
                            <hasSupporter>false</hasSupporter>
                            <canOpenDeposit>true</canOpenDeposit>
                            <isExternal>false</isExternal>
                            <parentNumber></parentNumber>
                            <rsCode>-1</rsCode>
                            <transactionCode>-1</transactionCode>
                            <otherValues/>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>0</responseTimeMillis>
                            <requestId></requestId>
                          </depositType>
                          <customerRelationInfos>
                            <com.fanap.business.deposit.service.valueobjects.CustomerRelationInfoVO>
                              <customerName>حميده اردستاني</customerName>
                              <customerNumber>13542</customerNumber>
                              <portion>100</portion>
                              <type>صاحب سپرده و امضاء</type>
                              <typeCode>depositOwnerAndSignerRelationType</typeCode>
                              <signType>ثابت</signType>
                            </com.fanap.business.deposit.service.valueobjects.CustomerRelationInfoVO>
                          </customerRelationInfos>
                          <withdrawTools>
                            <com.fanap.domain.shared.CategoryElement>
                              <value>دستور پرداخت</value>
                              <id>0</id>
                              <version>0</version>
                            </com.fanap.domain.shared.CategoryElement>
                            <com.fanap.domain.shared.CategoryElement>
                              <value>کارت</value>
                              <id>0</id>
                              <version>0</version>
                            </com.fanap.domain.shared.CategoryElement>
                          </withdrawTools>
                          <withdrawToolsElements>
                            <com.fanap.domain.shared.ConstantCategoryElement>
                              <code>orderedPaymentTool</code>
                              <value>دستور پرداخت</value>
                              <id>0</id>
                              <version>0</version>
                            </com.fanap.domain.shared.ConstantCategoryElement>
                            <com.fanap.domain.shared.ConstantCategoryElement>
                              <code>cardTool</code>
                              <value>کارت</value>
                              <id>0</id>
                              <version>0</version>
                            </com.fanap.domain.shared.ConstantCategoryElement>
                          </withdrawToolsElements>
                          <rsCode>DE_01</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues>
                            <entry>
                              <string>depositOpeningDate</string>
                              <string>1399/02/13</string>
                            </entry>
                            <entry>
                              <string>depositIsReal</string>
                              <string>true</string>
                            </entry>
                            <entry>
                              <string>depositSerialNumber</string>
                              <string>7</string>
                            </entry>
                            <entry>
                              <string>depositBranchCode</string>
                              <string>1</string>
                            </entry>
                            <entry>     
                              <string>iban</string>
                              <null/>
                            </entry>
                            <entry>
                              <string>mainCustomerNumber</string>
                              <string>13542</string>
                            </entry>
                            <entry>
                              <string>fullHolderCustomerNumber</string>
                              <string>13542</string>
                            </entry>
                          </otherValues>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>23759</responseTimeMillis>
                          <requestDateTime>1399/04/28-18:17.35.225</requestDateTime>
                          <responseDateTime>1399/04/28-18:17.58.984</responseDateTime>
                        </com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }

}
