using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;

namespace MediatorTests.Public.BusinessRuleEngine.Service.IsValidClientAccountNumbers
{
    public class FlowTest : MediatorInitializer<Mediator.BusinessRuleService.IsValidClientAccountNumbers.Mediator>
    {
        public Mediator.Core.IssueDocument.Mediator Mediator1 =>
           (Mediator.Core.IssueDocument.Mediator)Activator.CreateInstance(typeof(Mediator.Core.IssueDocument.Mediator));

        [Fact]
        public async Task Mediator_WithEmptySorceAccount_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.Body = @"{
    ""DestinationAccountNumber"": {
        ""Common"": {
            ""SpecialError"": null,
            ""GeneralError"": null,
            ""ErrorStatusCode"": 0
        },
        ""SpecificError"": null,
        ""ErrorStatusCode"": 0,
        ""PropName"": ""DestinationAccountNumber"",
        ""PropTypeName"": ""String"",
        ""Values"": [
            """"
        ]
    },
    ""SourceAccountNumber"": {
        ""Common"": {
            ""SpecialError"": null,
            ""GeneralError"": null,
            ""ErrorStatusCode"": 0
        },
        ""SpecificError"": null,
        ""ErrorStatusCode"": 0,
        ""PropName"": ""SourceAccountNumber"",
        ""PropTypeName"": ""String"",
        ""Values"": [
            """"
        ]
    }
}";
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithValidData_IssueDocumentReturnSuccessfulResult()
        {
            DispatcherMessage.Body = @"{
    ""DestinationAccountNumber"": {
        ""Common"": {
            ""SpecialError"": null,
            ""GeneralError"": null,
            ""ErrorStatusCode"": 0
        },
        ""SpecificError"": null,
        ""ErrorStatusCode"": 0,
        ""PropName"": ""DestinationAccountNumber"",
        ""PropTypeName"": ""String"",
        ""Values"": [
            ""1.1121.10010.5""
        ]
    },
    ""SourceAccountNumber"": {
        ""Common"": {
            ""SpecialError"": null,
            ""GeneralError"": null,
            ""ErrorStatusCode"": 0
        },
        ""SpecificError"": null,
        ""ErrorStatusCode"": 0,
        ""PropName"": ""SourceAccountNumber"",
        ""PropTypeName"": ""String"",
        ""Values"": [
            ""1.1121.10010.4""
        ]
    }
}";
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO>
  <customerNumber>10010</customerNumber>
  <depositInfoVOs>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.1121.10010.3</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي نقدي ضمانت نامه ها ريالی فاطمه حيدري</depositTitle>
      <depositTypeNumber>1121</depositTypeNumber>
      <depositTypeTitle>نقدي ضمانت نامه هاا</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>openState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR960570000111200010010203</depositIban>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.1121.10010.4</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي نقدي ضمانت نامه ها ريالی فاطمه حيدري</depositTitle>
      <depositTypeNumber>1121</depositTypeNumber>
      <depositTypeTitle>نقدي ضمانت نامه هاا</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>openState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR850570000111200010010207</depositIban>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.1121.10010.5</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي نقدي ضمانت نامه ها ريالی فاطمه حيدري</depositTitle>
      <depositTypeNumber>1121</depositTypeNumber>
      <depositTypeTitle>نقدي ضمانت نامه هاا</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>openState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR420570000111200010010205</depositIban>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.1121.10010.6</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي سرمايه گذاري كوتاه مدت حقيقي6- ريالی فاطمه حيدري</depositTitle>
      <depositTypeNumber>10</depositTypeNumber>
      <depositTypeTitle>سرمايه گذاري كوتاه مدت حقيقي7-</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>openState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR770640000100100010010011</depositIban>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
  </depositInfoVOs>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>49452</responseTimeMillis>
  <requestDateTime>1400/02/28-16:26.14.072</requestDateTime>
  <responseDateTime>1400/02/28-16:27.03.524</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"": ""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",
                            ""TransferBillNumber"":""1000643"",
                            ""SourceAccount"":""1.31.10000002.4"",
                            ""DocumentItemType"":""Deposit"",
                            ""SourceAmount"":10000,
                            ""SourceComment"":""انتقال وجه تست"",
                            ""Creditors"":[
	                            {""DestinationAccount"":""1.10.1.43"",
		                            ""DocumentItemType"":""Deposit"",
		                            ""BranchCode"":997,
	                            ""DestinationAmount"":4000,
	                            ""DestinationComment"":""شرح مقصد1""},
	                            {""DestinationAccount"":""1.10.1.45"",
		                            ""DocumentItemType"":""Deposit"",
	                            ""DestinationAmount"":6000,
	                            ""DestinationComment"":""شرح مقصد2""}]}");
            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>1.10.1.43</depositNumber>
    <depositIBAN>**********</depositIBAN>
    <currentAmount>24401213</currentAmount>
    <currentWithdrawableAmount>24401213</currentWithdrawableAmount>
    <rsCode>DE_01</rsCode>
    <transactionCode>0.0.0.0:8080$689_1604840245871_admin_10.20.11.112_100</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>1-99-1-IRR-1901293</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>8346</responseTimeMillis>
    <requestDateTime>1399/08/18-16:27.18.788</requestDateTime>
    <responseDateTime>1399/08/18-16:27.27.134</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>1.10068.2</depositNumber>
    <depositIBAN>**********</depositIBAN>
    <currentAmount>190</currentAmount>
    <currentWithdrawableAmount>190</currentWithdrawableAmount>
    <rsCode>DE_01</rsCode>
    <transactionCode>0.0.0.0:8080$689_1604840245871_admin_10.20.11.112_100</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>1-99-1-IRR-1901293</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>8346</responseTimeMillis>
    <requestDateTime>1399/08/18-16:27.18.788</requestDateTime>
    <responseDateTime>1399/08/18-16:27.27.134</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>202.10.1.9</depositNumber>
    <depositIBAN>**********</depositIBAN>
    <currentAmount>512</currentAmount>
    <currentWithdrawableAmount>512</currentWithdrawableAmount>
    <rsCode>DE_01</rsCode>
    <transactionCode>0.0.0.0:8080$689_1604840245871_admin_10.20.11.112_100</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>1-99-202-IRR-6367027</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>8346</responseTimeMillis>
    <requestDateTime>1399/08/18-16:27.18.788</requestDateTime>
    <responseDateTime>1399/08/18-16:27.27.134</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
</list>";
            await Mediator1.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithValidData_IssueDocumentReturnUnSuccessfulResult()
        {
            DispatcherMessage.Body = @"{
    ""DestinationAccountNumber"": {
        ""Common"": {
            ""SpecialError"": null,
            ""GeneralError"": null,
            ""ErrorStatusCode"": 0
        },
        ""SpecificError"": null,
        ""ErrorStatusCode"": 0,
        ""PropName"": ""DestinationAccountNumber"",
        ""PropTypeName"": ""String"",
        ""Values"": [
            ""1.1121.10010.5""
        ]
    },
    ""SourceAccountNumber"": {
        ""Common"": {
            ""SpecialError"": null,
            ""GeneralError"": null,
            ""ErrorStatusCode"": 0
        },
        ""SpecificError"": null,
        ""ErrorStatusCode"": 0,
        ""PropName"": ""SourceAccountNumber"",
        ""PropTypeName"": ""String"",
        ""Values"": [
            ""1.1121.10010.4""
        ]
    }
}";
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO>
  <customerNumber>10010</customerNumber>
  <depositInfoVOs>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.1121.10010.3</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي نقدي ضمانت نامه ها ريالی فاطمه حيدري</depositTitle>
      <depositTypeNumber>1121</depositTypeNumber>
      <depositTypeTitle>نقدي ضمانت نامه هاا</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>openState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR960570000111200010010203</depositIban>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.1121.10010.4</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي نقدي ضمانت نامه ها ريالی فاطمه حيدري</depositTitle>
      <depositTypeNumber>1121</depositTypeNumber>
      <depositTypeTitle>نقدي ضمانت نامه هاا</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>openState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR850570000111200010010207</depositIban>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.1121.10010.5</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي نقدي ضمانت نامه ها ريالی فاطمه حيدري</depositTitle>
      <depositTypeNumber>1121</depositTypeNumber>
      <depositTypeTitle>نقدي ضمانت نامه هاا</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>openState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR420570000111200010010205</depositIban>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.1121.10010.6</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي سرمايه گذاري كوتاه مدت حقيقي6- ريالی فاطمه حيدري</depositTitle>
      <depositTypeNumber>10</depositTypeNumber>
      <depositTypeTitle>سرمايه گذاري كوتاه مدت حقيقي7-</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>openState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR770640000100100010010011</depositIban>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
  </depositInfoVOs>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>49452</responseTimeMillis>
  <requestDateTime>1400/02/28-16:26.14.072</requestDateTime>
  <responseDateTime>1400/02/28-16:27.03.524</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"": ""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",
                            ""TransferBillNumber"":""1000643"",
                            ""SourceAccount"":""1.31.10000002.4"",
                            ""DocumentItemType"":""Deposit"",
                            ""SourceAmount"":10000,
                            ""SourceComment"":""انتقال وجه تست"",
                            ""Creditors"":[
	                            {""DestinationAccount"":""1.10.1.43"",
		                            ""DocumentItemType"":""Deposit"",
		                            ""BranchCode"":997,
	                            ""DestinationAmount"":4000,
	                            ""DestinationComment"":""شرح مقصد1""},
	                            {""DestinationAccount"":""1.10.1.45"",
		                            ""DocumentItemType"":""Deposit"",
	                            ""DestinationAmount"":6000,
	                            ""DestinationComment"":""شرح مقصد2""}]}");
            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list>
                  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                    <rsCode>AC_17</rsCode>
                    <transactionCode>-1</transactionCode>
                    <otherValues/>
                    <errorMessage>شناسه سرفصل نادرست است. کد : 1.10.1.43</errorMessage>
                    <responseTimeMillis>6723</responseTimeMillis>
                    <requestDateTime>1399/08/18-16:49.45.996</requestDateTime>
                    <responseDateTime>1399/08/18-16:49.52.719</responseDateTime>
                  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                </list>";
            await Mediator1.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("Message : شناسه سرفصل نادرست است", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
       [Fact]
        public async Task Mediator_AccountsIsNotValid_RsCode2986()
        {
            DispatcherMessage.Body = @"{
    ""DestinationAccountNumber"": {
        ""Common"": {
            ""SpecialError"": null,
            ""GeneralError"": null,
            ""ErrorStatusCode"": 0
        },
        ""SpecificError"": null,
        ""ErrorStatusCode"": 0,
        ""PropName"": ""DestinationAccountNumber"",
        ""PropTypeName"": ""String"",
        ""Values"": [
            ""1.1121.10010.2""
        ]
    },
    ""SourceAccountNumber"": {
        ""Common"": {
            ""SpecialError"": null,
            ""GeneralError"": null,
            ""ErrorStatusCode"": 0
        },
        ""SpecificError"": null,
        ""ErrorStatusCode"": 0,
        ""PropName"": ""SourceAccountNumber"",
        ""PropTypeName"": ""String"",
        ""Values"": [
            ""1.1121.10010.1""
        ]
    }
}";
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO>
  <customerNumber>10010</customerNumber>
  <depositInfoVOs>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.1121.10010.3</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي نقدي ضمانت نامه ها ريالی فاطمه حيدري</depositTitle>
      <depositTypeNumber>1121</depositTypeNumber>
      <depositTypeTitle>نقدي ضمانت نامه هاا</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>openState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR960570000111200010010203</depositIban>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.1121.10010.4</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي نقدي ضمانت نامه ها ريالی فاطمه حيدري</depositTitle>
      <depositTypeNumber>1121</depositTypeNumber>
      <depositTypeTitle>نقدي ضمانت نامه هاا</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>openState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR850570000111200010010207</depositIban>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.1121.10010.5</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي نقدي ضمانت نامه ها ريالی فاطمه حيدري</depositTitle>
      <depositTypeNumber>1121</depositTypeNumber>
      <depositTypeTitle>نقدي ضمانت نامه هاا</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>openState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR420570000111200010010205</depositIban>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.1121.10010.6</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي سرمايه گذاري كوتاه مدت حقيقي6- ريالی فاطمه حيدري</depositTitle>
      <depositTypeNumber>10</depositTypeNumber>
      <depositTypeTitle>سرمايه گذاري كوتاه مدت حقيقي7-</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>openState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR770640000100100010010011</depositIban>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
  </depositInfoVOs>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>49452</responseTimeMillis>
  <requestDateTime>1400/02/28-16:26.14.072</requestDateTime>
  <responseDateTime>1400/02/28-16:27.03.524</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2986", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
