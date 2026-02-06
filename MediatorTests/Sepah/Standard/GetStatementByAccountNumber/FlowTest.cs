using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Standard.GetStatementByAccountNumber
{
    public class FlowTest : MediatorInitializer<Mediator.Core.GetStatementByAccountNumber.Mediator>
    {
        [Fact]
        public async Task Mediator_SuccessFull()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""AccountNumber"": ""1.10.6364.1"",
                                                                    ""FromDate"": ""1399/01/01"",
                                                                    ""ToDate"": ""1399/11/14"",
                                                                    ""FromTime"": ""00:00:00.00000"",
                                                                    ""ToTime"": ""23:59:59.99999"",
                                                                    ""ResultCount"": ""5"",
                                                                    ""FirstResult"": ""200""
                                                                }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list>
  <com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO>
    <accountNumber>1.10.6364.1</accountNumber>
    <balanceAmount>20082785220867</balanceAmount>
    <bed>1</bed>
    <transactionDate>1399/09/18</transactionDate>
    <transactionTime>09:33.08.820512</transactionTime>
    <transactionDescriptionCode>44</transactionDescriptionCode>
    <sideNationalCode></sideNationalCode>
    <docNumber>0.0.0.0:8080$1006_1607407322859_admin_10.20.11.112_100</docNumber>
    <operatorCode>18828539517</operatorCode>
    <specialNumber></specialNumber>
    <optionalDescription>حساب اصلی سپرده مشتریان- بابت نامه شماره : 1458507058513 - به علت : دستور مقام قضایی - _سند انسداد سپرده 1.10.6364.1 بابت نامه شماره : 1458507058513 - به علت : دستور مقام قضایی - </optionalDescription>
    <eventTypeName>1-99-1-IRR-1934992</eventTypeName>
    <rsCode>DE_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues>
      <entry>
        <string>sideImd</string>
        <string></string>
      </entry>
      <entry>
        <string>terminalNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>acquirerImd</string>
        <string></string>
      </entry>
      <entry>
        <string>sideCardNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>pursuitNumber</string>
        <string>0.0.0.0:8080$1006_1607407322859_admin_10.20.11.112_100</string>
      </entry>
      <entry>
        <string>coreTime</string>
        <string>09:33.08.820512</string>
      </entry>
      <entry>
        <string>accountNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>sideName</string>
        <string></string>
      </entry>
      <entry>
        <string>operatorCode</string>
        <string>18828539517</string>
      </entry>
      <entry>
        <string>sideAccountNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>coreDate</string>
        <string>1399/09/18</string>
      </entry>
      <entry>
        <string>secondaryBillSerialNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>rrn</string>
        <string>1-99-1-IRR-1934992</string>
      </entry>
      <entry>
        <string>acquireCode</string>
        <string></string>
      </entry>
      <entry>
        <string>acquireName</string>
        <string></string>
      </entry>
      <entry>
        <string>optionalDescription</string>
        <string>حساب اصلی سپرده مشتریان- بابت نامه شماره : 1458507058513 - به علت : دستور مقام قضایی - _سند انسداد سپرده 1.10.6364.1 بابت نامه شماره : 1458507058513 - به علت : دستور مقام قضایی - </string>
      </entry>
      <entry>
        <string>gateType</string>
        <string></string>
      </entry>
      <entry>
        <string>cardNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>gateSequence</string>
        <string></string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>10425</responseTimeMillis>
    <requestDateTime>1399/12/11-11:05.04.813</requestDateTime>
    <responseDateTime>1399/12/11-11:05.15.238</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO>
  <com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO>
    <accountNumber>1.10.6364.1</accountNumber>
    <balanceAmount>20082785220868</balanceAmount>
    <bed>1</bed>
    <transactionDate>1399/09/17</transactionDate>
    <transactionTime>15:39.21.547474</transactionTime>
    <transactionDescriptionCode>44</transactionDescriptionCode>
    <sideNationalCode></sideNationalCode>
    <docNumber>0.0.0.0:8080$204_1607342896398_admin_10.20.11.112_100</docNumber>
    <operatorCode>18828310244</operatorCode>
    <specialNumber></specialNumber>
    <optionalDescription>حساب اصلی سپرده مشتریان- بابت نامه شماره : 145850700513 - به علت : دستور مقام قضایی - _سند انسداد سپرده 1.10.6364.1 بابت نامه شماره : 145850700513 - به علت : دستور مقام قضایی - </optionalDescription>
    <eventTypeName>1-99-1-IRR-1934696</eventTypeName>
    <rsCode>DE_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues>
      <entry>
        <string>sideImd</string>
        <string></string>
      </entry>
      <entry>
        <string>terminalNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>acquirerImd</string>
        <string></string>
      </entry>
      <entry>
        <string>sideCardNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>pursuitNumber</string>
        <string>0.0.0.0:8080$204_1607342896398_admin_10.20.11.112_100</string>
      </entry>
      <entry>
        <string>coreTime</string>
        <string>15:39.21.547474</string>
      </entry>
      <entry>
        <string>accountNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>sideName</string>
        <string></string>
      </entry>
      <entry>
        <string>operatorCode</string>
        <string>18828310244</string>
      </entry>
      <entry>
        <string>sideAccountNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>coreDate</string>
        <string>1399/09/17</string>
      </entry>
      <entry>
        <string>secondaryBillSerialNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>rrn</string>
        <string>1-99-1-IRR-1934696</string>
      </entry>
      <entry>
        <string>acquireCode</string>
        <string></string>
      </entry>
      <entry>
        <string>acquireName</string>
        <string></string>
      </entry>
      <entry>
        <string>optionalDescription</string>
        <string>حساب اصلی سپرده مشتریان- بابت نامه شماره : 145850700513 - به علت : دستور مقام قضایی - _سند انسداد سپرده 1.10.6364.1 بابت نامه شماره : 145850700513 - به علت : دستور مقام قضایی - </string>
      </entry>
      <entry>
        <string>gateType</string>
        <string></string>
      </entry>
      <entry>
        <string>cardNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>gateSequence</string>
        <string></string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>10425</responseTimeMillis>
    <requestDateTime>1399/12/11-11:05.04.813</requestDateTime>
    <responseDateTime>1399/12/11-11:05.15.238</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO>
  <com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO>
    <accountNumber>1.10.6364.1</accountNumber>
    <balanceAmount>20082785220869</balanceAmount>
    <bed>1</bed>
    <transactionDate>1399/09/17</transactionDate>
    <transactionTime>14:31.15.83672</transactionTime>
    <transactionDescriptionCode>44</transactionDescriptionCode>
    <sideNationalCode></sideNationalCode>
    <docNumber>0.0.0.0:8080$16_1607338808304_admin_10.20.11.112_100</docNumber>
    <operatorCode>18828289752</operatorCode>
    <specialNumber></specialNumber>
    <optionalDescription>حساب اصلی سپرده مشتریان- بابت نامه شماره : 145850700583 - به علت : دستور مقام قضایی - _سند انسداد سپرده 1.10.6364.1 بابت نامه شماره : 145850700583 - به علت : دستور مقام قضایی - </optionalDescription>
    <eventTypeName>1-99-1-IRR-1934635</eventTypeName>
    <rsCode>DE_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues>
      <entry>
        <string>sideImd</string>
        <string></string>
      </entry>
      <entry>
        <string>terminalNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>acquirerImd</string>
        <string></string>
      </entry>
      <entry>
        <string>sideCardNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>pursuitNumber</string>
        <string>0.0.0.0:8080$16_1607338808304_admin_10.20.11.112_100</string>
      </entry>
      <entry>
        <string>coreTime</string>
        <string>14:31.15.83672</string>
      </entry>
      <entry>
        <string>accountNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>sideName</string>
        <string></string>
      </entry>
      <entry>
        <string>operatorCode</string>
        <string>18828289752</string>
      </entry>
      <entry>
        <string>sideAccountNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>coreDate</string>
        <string>1399/09/17</string>
      </entry>
      <entry>
        <string>secondaryBillSerialNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>rrn</string>
        <string>1-99-1-IRR-1934635</string>
      </entry>
      <entry>
        <string>acquireCode</string>
        <string></string>
      </entry>
      <entry>
        <string>acquireName</string>
        <string></string>
      </entry>
      <entry>
        <string>optionalDescription</string>
        <string>حساب اصلی سپرده مشتریان- بابت نامه شماره : 145850700583 - به علت : دستور مقام قضایی - _سند انسداد سپرده 1.10.6364.1 بابت نامه شماره : 145850700583 - به علت : دستور مقام قضایی - </string>
      </entry>
      <entry>
        <string>gateType</string>
        <string></string>
      </entry>
      <entry>
        <string>cardNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>gateSequence</string>
        <string></string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>10425</responseTimeMillis>
    <requestDateTime>1399/12/11-11:05.04.813</requestDateTime>
    <responseDateTime>1399/12/11-11:05.15.238</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO>
  <com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO>
    <accountNumber>1.10.6364.1</accountNumber>
    <balanceAmount>20082785220870</balanceAmount>
    <bes>100</bes>
    <transactionDate>1399/09/17</transactionDate>
    <transactionTime>10:31.03.633079</transactionTime>
    <transactionDescriptionCode>44</transactionDescriptionCode>
    <sideNationalCode></sideNationalCode>
    <docNumber>0.0.0.0:8080$620_1607324396413_admin_10.20.11.112_1</docNumber>
    <operatorCode>18828233353</operatorCode>
    <specialNumber></specialNumber>
    <optionalDescription>بند  برگشتی پرداخت قسط تسهیلات شماره 1-1212-10045-16شماره 1- انتقالی_سند برگشتی: سند پرداخت قسط تسهيلات1-1212-10045-16عبدالله نوراحمد(1-99-1-IRR-1934508)</optionalDescription>
    <eventTypeName>1-99-1-IRR-1934514</eventTypeName>
    <rsCode>DE_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues>
      <entry>
        <string>sideImd</string>
        <string></string>
      </entry>
      <entry>
        <string>terminalNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>acquirerImd</string>
        <string></string>
      </entry>
      <entry>
        <string>sideCardNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>pursuitNumber</string>
        <string>0.0.0.0:8080$620_1607324396413_admin_10.20.11.112_1</string>
      </entry>
      <entry>
        <string>coreTime</string>
        <string>10:31.03.633079</string>
      </entry>
      <entry>
        <string>accountNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>sideName</string>
        <string></string>
      </entry>
      <entry>
        <string>operatorCode</string>
        <string>18828233353</string>
      </entry>
      <entry>
        <string>sideAccountNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>coreDate</string>
        <string>1399/09/17</string>
      </entry>
      <entry>
        <string>secondaryBillSerialNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>rrn</string>
        <string>1-99-1-IRR-1934514</string>
      </entry>
      <entry>
        <string>acquireCode</string>
        <string></string>
      </entry>
      <entry>
        <string>acquireName</string>
        <string></string>
      </entry>
      <entry>
        <string>optionalDescription</string>
        <string>بند  برگشتی پرداخت قسط تسهیلات شماره 1-1212-10045-16شماره 1- انتقالی_سند برگشتی: سند پرداخت قسط تسهيلات1-1212-10045-16عبدالله نوراحمد(1-99-1-IRR-1934508)</string>
      </entry>
      <entry>
        <string>gateType</string>
        <string></string>
      </entry>
      <entry>
        <string>cardNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>gateSequence</string>
        <string></string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>10425</responseTimeMillis>
    <requestDateTime>1399/12/11-11:05.04.813</requestDateTime>
    <responseDateTime>1399/12/11-11:05.15.238</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO>
  <com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO>
    <accountNumber>1.10.6364.1</accountNumber>
    <balanceAmount>20082785220770</balanceAmount>
    <bed>100</bed>
    <transactionDate>1399/09/17</transactionDate>
    <transactionTime>10:23.21.793403</transactionTime>
    <transactionDescriptionCode>44</transactionDescriptionCode>
    <sideNationalCode></sideNationalCode>
    <docNumber>0.0.0.0:8080$604_1607323934001_admin_10.20.11.112_1</docNumber>
    <operatorCode>18828231287</operatorCode>
    <specialNumber></specialNumber>
    <optionalDescription>پرداخت قسط تسهیلات شماره 1-1212-10045-16شماره 1- انتقالی_سند پرداخت قسط تسهيلات1-1212-10045-16عبدالله نوراحمد</optionalDescription>
    <eventTypeName>1-99-1-IRR-1934508</eventTypeName>
    <rsCode>DE_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues>
      <entry>
        <string>sideImd</string>
        <string></string>
      </entry>
      <entry>
        <string>terminalNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>acquirerImd</string>
        <string></string>
      </entry>
      <entry>
        <string>sideCardNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>pursuitNumber</string>
        <string>0.0.0.0:8080$604_1607323934001_admin_10.20.11.112_1</string>
      </entry>
      <entry>
        <string>coreTime</string>
        <string>10:23.21.793403</string>
      </entry>
      <entry>
        <string>accountNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>sideName</string>
        <string></string>
      </entry>
      <entry>
        <string>operatorCode</string>
        <string>18828231287</string>
      </entry>
      <entry>
        <string>sideAccountNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>coreDate</string>
        <string>1399/09/17</string>
      </entry>
      <entry>
        <string>secondaryBillSerialNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>rrn</string>
        <string>1-99-1-IRR-1934508</string>
      </entry>
      <entry>
        <string>acquireCode</string>
        <string></string>
      </entry>
      <entry>
        <string>acquireName</string>
        <string></string>
      </entry>
      <entry>
        <string>optionalDescription</string>
        <string>پرداخت قسط تسهیلات شماره 1-1212-10045-16شماره 1- انتقالی_سند پرداخت قسط تسهيلات1-1212-10045-16عبدالله نوراحمد</string>
      </entry>
      <entry>
        <string>gateType</string>
        <string></string>
      </entry>
      <entry>
        <string>cardNumber</string>
        <string></string>
      </entry>
      <entry>
        <string>gateSequence</string>
        <string></string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>10425</responseTimeMillis>
    <requestDateTime>1399/12/11-11:05.04.813</requestDateTime>
    <responseDateTime>1399/12/11-11:05.15.238</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO>
</list>
";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidAccountNumber()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""AccountNumber"": ""1.10.6364.123"",
                                                                    ""FromDate"": ""1399/01/01"",
                                                                    ""ToDate"": ""1399/11/14"",
                                                                    ""FromTime"": ""00:00:00.00000"",
                                                                    ""ToTime"": ""23:59:59.99999"",
                                                                    ""ResultCount"": ""5"",
                                                                    ""FirstResult"": ""200""
                                                                }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list>
  <com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO>
    <rsCode>DE_06</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>شماره سپرده وارد شده نامعتبر است.</errorMessage>
    <responseTimeMillis>13570</responseTimeMillis>
    <requestDateTime>1399/12/11-11:06.13.383</requestDateTime>
    <responseDateTime>1399/12/11-11:06.26.953</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO>
</list>
";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1079", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_AccountNumberEmpty_1038()
        {
            DispatcherMessage.SetExtraValue("MainAccountNumber",null);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""AccountNumber"": """",
                                                                    ""FromDate"": ""1399/01/01"",
                                                                    ""ToDate"": ""1399/11/14"",
                                                                    ""FromTime"": ""00:00:00.00000"",
                                                                    ""ToTime"": ""23:59:59.99999"",
                                                                    ""ResultCount"": ""5"",
                                                                    ""FirstResult"": ""200""
                                                                }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_InvalidFromDateFormat_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""AccountNumber"": ""1.10.6364.1"",
                                                                    ""FromDate"": ""1399-01-01"",
                                                                    ""ToDate"": ""1399/11/14"",
                                                                    ""FromTime"": ""00:00:00.00000"",
                                                                    ""ToTime"": ""23:59:59.99999"",
                                                                    ""ResultCount"": ""5"",
                                                                    ""FirstResult"": ""200""
                                                                }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_EmptyToDate_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""AccountNumber"": ""1.10.6364.1"",
                                                                    ""FromDate"": ""1399/01/01"",
                                                                    ""ToDate"": """",
                                                                    ""FromTime"": ""00:00:00.00000"",
                                                                    ""ToTime"": ""23:59:59.99999"",
                                                                    ""ResultCount"": ""5"",
                                                                    ""FirstResult"": ""200""
                                                                }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
    }
}
