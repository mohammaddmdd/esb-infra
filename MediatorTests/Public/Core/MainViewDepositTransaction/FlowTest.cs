using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Core.MainViewDepositTransaction
{
    public class FlowTest : MediatorInitializer<Mediator.Core.MainViewDepositTransaction.Mediator>
    {
        public static IEnumerable<object[]> invalidData = new List<object[]>()
        {
            new object[] {@"{""DepositNumber"":"""",""FromDate"":""1399/01/01"",""ToDate"":""1399/12/27"",""ResultCount"":""2"",""FirstIndex"":""10"",""FromTime"":""00:00:00"",""ToTime"":""23:59:00""}"},
            new object[] {@"{""DepositNumber"":""1.10.6364.1"",""FromDate"":"""",""ToDate"":""1399/12/27"",""ResultCount"":""2"",""FirstIndex"":""10"",""FromTime"":""00:00:00"",""ToTime"":""23:59:00""}"},
            new object[] {@"{""DepositNumber"":""1.10.6364.1"",""FromDate"":""13990412"",""ToDate"":""1399/12/27"",""ResultCount"":""2"",""FirstIndex"":""10"",""FromTime"":""00:00:00"",""ToTime"":""23:59:00""}"},
            new object[] {@"{""DepositNumber"":""1.10.6364.1"",""FromDate"":""1399/01/01"",""ToDate"":"""",""ResultCount"":""2"",""FirstIndex"":""10"",""FromTime"":""00:00:00"",""ToTime"":""23:59:00""}"},
            new object[] {@"{""DepositNumber"":""1.10.6364.1"",""FromDate"":""1399/01/01"",""ToDate"":""13991212"",""ResultCount"":""2"",""FirstIndex"":""10"",""FromTime"":""00:00:00"",""ToTime"":""23:59:00""}"},
            new object[] {@"{""DepositNumber"":""1.10.6364.1"",""FromDate"":""1399/01/01"",""ToDate"":""1399/12/27"",""ResultCount"":""2"",""FirstIndex"":""10"",""FromTime"":""000000"",""ToTime"":""23:59:00""}"},
            new object[] {@"{""DepositNumber"":""1.10.6364.1"",""FromDate"":""1399/01/01"",""ToDate"":""1399/12/27"",""ResultCount"":""2"",""FirstIndex"":""10"",""FromTime"":""00:00:00"",""ToTime"":""235900""}"},
            new object[] {@"{""DepositNumber"":""1.10.6364.1"",""FromDate"":""1399/01/01"",""ToDate"":""1399/12/27"",""ResultCount"":""2"",""FirstIndex"":""s"",""FromTime"":""00:00:00"",""ToTime"":""23:59:00""}"},
            new object[] {@"{""DepositNumber"":""1.10.6364.1"",""FromDate"":""1399/01/01"",""ToDate"":""1399/12/27"",""ResultCount"":""v"",""FirstIndex"":""10"",""FromTime"":""00:00:00"",""ToTime"":""23:59:00""}"},
            new object[] {@"{""DepositNumber"":""1.10.6364.1"",""FromDate"":""1399/01/01"",""ToDate"":""1399/12/27"",""ResultCount"":""v"",""FirstIndex"":""10"",""FromTime"":""00:00:00"",""ToTime"":""23:59:00"",""FromTransactionAmount"":""100"",""ToTransactionAmount"":""10""}"},
        };
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumber"":""1.10.6364.1"",""FromDate"":""1399/01/01"",""ToDate"":""1399/12/27"",""ResultCount"":""2"",""Currencies"":""364"",""FirstIndex"":""10"",""FromTime"":""00:00:00"",""ToTime"":""23:59:00""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list>
  <com.fanap.business.deposit.service.valueobjects.DepositTransactionLogs>
    <depositNumber>1.10.6364.1</depositNumber>
    <depositType>
      <number>10</number>
      <title></title>
      <depositTypeKind>1</depositTypeKind>
      <isSpecial>false</isSpecial>
      <withdrawRight>true</withdrawRight>
      <depositRight>true</depositRight>
      <canOverWithdraw>false</canOverWithdraw>
      <hasSupporter>false</hasSupporter>
      <canOpenDeposit>false</canOpenDeposit>
      <isExternal>false</isExternal>
      <parentNumber>1</parentNumber>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </depositType>
    <logs>
      <com.fanap.business.deposit.service.valueobjects.DepositLogVO>
        <userName> admin</userName>
        <debtorAmount>50000</debtorAmount>
        <branchCode>201</branchCode>
        <machineIP>10.20.151.130</machineIP>
        <depositNumber>1.10.6364.1</depositNumber>
        <amount>20212984207894</amount>
        <eventTypeName>1-99-1-IRR-2225375</eventTypeName>
        <transactionAmount>50000</transactionAmount>
        <date>1399/11/25</date>
        <time>14:00.45.593621</time>
        <description></description>
        <userCode>18859843669</userCode>
        <currencyName>Ø±ÙŠØ§Ù„</currencyName>
        <rsCode>-1</rsCode>
        <transactionCode>10.20.11.160:8080$1746_1613212164721_admin_10.20.151.130_201</transactionCode>
        <otherValues>
          <entry>
            <string>uniqueField</string>
            <string>1613212245593</string>
          </entry>
          <entry>
            <string>initDocumentNumber</string>
            <string></string>
          </entry>
          <entry>
            <string>transferMoneyBillNumber</string>
            <string>1613212164831_admin</string>
          </entry>
          <entry>
            <string>chequeNumbers</string>
            <string></string>
          </entry>
          <entry>
            <string>secondaryBillSerialNumber</string>
            <string></string>
          </entry>
        </otherValues>
        <errorMessage></errorMessage>
        <responseTimeMillis>0</responseTimeMillis>
        <requestId></requestId>
      </com.fanap.business.deposit.service.valueobjects.DepositLogVO>
    </logs>
    <currentAmount>20212984089394</currentAmount>
    <currentWithdrawableAmount>20212984089394</currentWithdrawableAmount>
    <currencyVO>
      <currencyName>Ø±ÙŠØ§Ù„</currencyName>
      <currencyISOCode>364</currencyISOCode>
      <currencySwiftCode>IRR</currencySwiftCode>
    </currencyVO>
    <rsCode>DE_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>7784</responseTimeMillis>
    <requestDateTime>1400/01/19-11:02.55.266</requestDateTime>
    <responseDateTime>1400/01/19-11:03.03.050</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.DepositTransactionLogs>
</list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidData_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumber"":""1.10.6364.1"",""FromDate"":""1399/01/01"",""ToDate"":""1399/12/27"",""ResultCount"":""2"",""Currencies"":""364"",""FirstIndex"":""10"",""FromTime"":""00:00:00"",""ToTime"":""23:59:00""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list>
  <com.fanap.business.deposit.service.valueobjects.DepositTransactionLogs>
    <depositNumber>1.10.</depositNumber>
    <errorMessage>سپرده ای با شماره 1.10. وجود ندارد.</errorMessage>
    <rsCode>DE_06</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage defined-in=""com.fanap.business.deposit.valueobjects.GeneralVO""></errorMessage>
    <responseTimeMillis>2511</responseTimeMillis>
    <requestDateTime>1400/01/19-11:01.50.700</requestDateTime>
    <responseDateTime>1400/01/19-11:01.53.211</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.DepositTransactionLogs>
</list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1079,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(invalidData))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task Mediator_ValidData_RsCode1122()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumber"":""1.10.6364.1"",""FromDate"":""1399/01/01"",""ToDate"":""1399/12/27"",""ResultCount"":""2"",""Currencies"":""364"",""FirstIndex"":""10"",""FromTime"":""00:00:00"",""ToTime"":""23:59:00"",""FromTransactionAmount"":""100"",""ToTransactionAmount"":""500""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list>
  <com.fanap.business.deposit.service.valueobjects.DepositTransactionLogs>
    <depositNumber>1.10.6364.1</depositNumber>
    <depositType>
      <number>10</number>
      <title>سرمايه گذاري كوتاه مدت حقيقي-</title>
      <depositTypeKind>1</depositTypeKind>
      <isSpecial>false</isSpecial>
      <withdrawRight>true</withdrawRight>
      <depositRight>true</depositRight>
      <canOverWithdraw>false</canOverWithdraw>
      <hasSupporter>false</hasSupporter>
      <canOpenDeposit>false</canOpenDeposit>
      <isExternal>false</isExternal>
      <parentNumber>1</parentNumber>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </depositType>
    <logs>
      <com.fanap.business.deposit.service.valueobjects.DepositLogVO>
        <userName> admin</userName>
        <debtorAmount>50000</debtorAmount>
        <branchCode>201</branchCode>
        <machineIP>10.20.151.130</machineIP>
        <depositNumber>1.10.6364.1</depositNumber>
        <amount>20212984207894</amount>
        <eventTypeName>1-99-1-IRR-2225375</eventTypeName>
        <transactionAmount>50000</transactionAmount>
        <date>1399/11/25</date>
        <time>14:00.45.593621</time>
        <description>دريافت کارمزد درخواست صدور چک بانکي_سند دريافت کارمزد درخواست صدور چک بانکي</description>
        <userCode>18859843669</userCode>
        <currencyName>ريال</currencyName>
        <rsCode>-1</rsCode>
        <transactionCode>10.20.11.160:8080$1746_1613212164721_admin_10.20.151.130_201</transactionCode>
        <otherValues>
          <entry>
            <string>uniqueField</string>
            <string>1613212245593</string>
          </entry>
          <entry>
            <string>sequenceCounter</string>
            <string></string>
          </entry>
          <entry>
            <string>transferMoneyBillNumber</string>
            <string>1613212164831_admin</string>
          </entry>
          <entry>
            <string>bankName</string>
            <string></string>
          </entry>
          <entry>
            <string>transactionSideDestDepositNum</string>
            <string></string>
          </entry>
          <entry>
            <string>sideAccountNumber</string>
            <string></string>
          </entry>
          <entry>
            <string>acquireName</string>
            <string></string>
          </entry>
          <entry>
            <string>transactionSideFirstName</string>
            <string></string>
          </entry>
          <entry>
            <string>gateType</string>
            <string></string>
          </entry>
          <entry>
            <string>sideImd</string>
            <string></string>
          </entry>
          <entry>
            <string>bankCode</string>
            <string></string>
          </entry>
          <entry>
            <string>acquirerImd</string>
            <string></string>
          </entry>
          <entry>
            <string>destCardNumber</string>
            <string></string>
          </entry>
          <entry>
            <string>initDocumentNumber</string>
            <string></string>
          </entry>
          <entry>
            <string>sideName</string>
            <string></string>
          </entry>
          <entry>
            <string>destDepositNumber</string>
            <string></string>
          </entry>
          <entry>
            <string>secondaryBillSerialNumber</string>
            <string></string>
          </entry>
          <entry>
            <string>transactionSideSrcDepositNum</string>
            <string></string>
          </entry>
          <entry>
            <string>rrn</string>
            <string></string>
          </entry>
          <entry>
            <string>transactionSideLastName</string>
            <string></string>
          </entry>
          <entry>
            <string>acquireCode</string>
            <string></string>
          </entry>
          <entry>
            <string>transactionChannel</string>
            <string></string>
          </entry>
          <entry>
            <string>terminalCode</string>
            <string></string>
          </entry>
          <entry>
            <string>chequeNumbers</string>
            <string></string>
          </entry>
          <entry>
            <string>srcCardNumber</string>
            <string></string>
          </entry>
        </otherValues>
        <errorMessage></errorMessage>
        <responseTimeMillis>0</responseTimeMillis>
        <requestId></requestId>
      </com.fanap.business.deposit.service.valueobjects.DepositLogVO>
      <com.fanap.business.deposit.service.valueobjects.DepositLogVO>
        <userName> admin</userName>
        <debtorAmount>5</debtorAmount>
        <branchCode>1</branchCode>
        <machineIP>255.255.255.255</machineIP>
        <depositNumber>1.10.6364.1</depositNumber>
        <amount>20212984257894</amount>
        <eventTypeName>1-99-1-IRR-2225086</eventTypeName>
        <transactionAmount>5</transactionAmount>
        <date>1399/11/23</date>
        <time>16:22.48.049403</time>
        <description>شرح بند سند بستانکار_شرح سند</description>
        <userCode>18859758947</userCode>
        <currencyName>ريال</currencyName>
        <rsCode>-1</rsCode>
        <transactionCode>0.0.0.0:8080$3_1613047845742_admin_255.255.255.255_1</transactionCode>
        <otherValues>
          <entry>
            <string>uniqueField</string>
            <string>1613047968049</string>
          </entry>
          <entry>
            <string>sequenceCounter</string>
            <string></string>
          </entry>
          <entry>
            <string>transferMoneyBillNumber</string>
            <string>1</string>
          </entry>
          <entry>
            <string>bankName</string>
            <string></string>
          </entry>
          <entry>
            <string>transactionSideDestDepositNum</string>
            <string></string>
          </entry>
          <entry>
            <string>sideAccountNumber</string>
            <string></string>
          </entry>
          <entry>
            <string>acquireName</string>
            <string></string>
          </entry>
          <entry>
            <string>transactionSideFirstName</string>
            <string></string>
          </entry>
          <entry>
            <string>gateType</string>
            <string></string>
          </entry>
          <entry>
            <string>sideImd</string>
            <string></string>
          </entry>
          <entry>
            <string>bankCode</string>
            <string></string>
          </entry>
          <entry>
            <string>acquirerImd</string>
            <string></string>
          </entry>
          <entry>
            <string>destCardNumber</string>
            <string></string>
          </entry>
          <entry>
            <string>initDocumentNumber</string>
            <string></string>
          </entry>
          <entry>
            <string>sideName</string>
            <string></string>
          </entry>
          <entry>
            <string>destDepositNumber</string>
            <string></string>
          </entry>
          <entry>
            <string>secondaryBillSerialNumber</string>
            <string></string>
          </entry>
          <entry>
            <string>transactionSideSrcDepositNum</string>
            <string></string>
          </entry>
          <entry>
            <string>rrn</string>
            <string></string>
          </entry>
          <entry>
            <string>transactionSideLastName</string>
            <string></string>
          </entry>
          <entry>
            <string>acquireCode</string>
            <string></string>
          </entry>
          <entry>
            <string>transactionChannel</string>
            <string></string>
          </entry>
          <entry>
            <string>terminalCode</string>
            <string></string>
          </entry>
          <entry>
            <string>chequeNumbers</string>
            <string></string>
          </entry>
          <entry>
            <string>srcCardNumber</string>
            <string></string>
          </entry>
        </otherValues>
        <errorMessage></errorMessage>
        <responseTimeMillis>0</responseTimeMillis>
        <requestId></requestId>
      </com.fanap.business.deposit.service.valueobjects.DepositLogVO>
    </logs>
    <currentAmount>19787034277798</currentAmount>
    <currentWithdrawableAmount>19787034277788</currentWithdrawableAmount>
    <currencyVO>
      <currencyName>ريال</currencyName>
      <currencyISOCode>364</currencyISOCode>
      <currencySwiftCode>IRR</currencySwiftCode>
    </currencyVO>
    <rsCode>DE_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues>
      <entry>
        <string>averageAmount</string>
        <string>12085679872382</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>5194</responseTimeMillis>
    <requestDateTime>1400/07/19-13:07.37.622</requestDateTime>
    <responseDateTime>1400/07/19-13:07.42.816</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.DepositTransactionLogs>
</list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1122", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
