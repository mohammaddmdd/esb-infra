using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.IssueDocument
{
    public class FlowTest : MediatorInitializer<Mediator.Core.IssueDocument.Mediator>
    {
        [Fact]
        public async Task EmptyItemSOC_WhileIsoCodeHasValue_ThrowMediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""ShowDocumentNumber"": true,
    ""TransactionId"": ""C5163-Ed0d3f18db6454180a0e56f89ebba4113-20220711165646158-3447"",
    ""TransferBillNumber"": ""انتقال وجه"",
    ""DocumentTitle"": ""شرح سند حسابداری1"",
    ""TerminalCode"": ""1"",
    ""TransactionChannel"": ""POS"",
    ""DocumentItem"": [
        {
            ""IsDeptor"": true,
            ""Personnelcode"": """",
            ""AccountNumber"": ""1.10068.2"",
            ""DocumentItemType"": ""DEPOSIT"",
            ""BranchCode"": """",
            ""Amount"": 10,
            ""Comment"": ""debtor1"",
            ""SecondaryBillSerialNumber"": ""1177777777"",
            ""TransactionFirstName"": ""محمد"",
            ""TransactionLastName"": ""محمدی"",
            ""SrcDepositNumber"": ""1.10068.2"",
            ""DestDepositNumber"": ""1.20.2010.2"",
            ""SideName"": ""علی"",
            ""SequenceCounter"": ""43"",
           ""IsoCode"": ""IRR"",
            ""RRN"": ""88"",
            ""AcquireBankId"": ""1"",
            ""AcquireBankCode"": ""57"",
            ""AcquireBankName"": ""pasargad""
        },
        {
            ""IsDeptor"": false,
            ""Personnelcode"": """",
            ""AccountNumber"": ""1.5055.22.1"",
            ""DocumentItemType"": ""DEPOSIT"",
            ""BranchCode"": """",
            ""Amount"": 10,
            ""Comment"": ""debtor1"",
            ""SecondaryBillSerialNumber"": ""1"",
            ""TransactionFirstName"": ""محسن"",
            ""TransactionLastName"": ""محسنی"",
            ""SrcDepositNumber"": ""203.10.10006.1"",
            ""DestDepositNumber"": ""1.20.2010.2"",
            ""SideName"": ""علی"",
            ""SequenceCounter"": ""43"",
            ""IsoCode"": ""IRR"",
            ""RRN"": ""88"",
            ""BillNumber"": ""15055221/43211/32""
        }
    ]
}
	                            ");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_ValidSpecialIssueDocument()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"", 
	                            ""TransferBillNumber"":""987"",
	                            ""DocumentTitle"":""تست اولیه"",
	                            ""DocumentItem"":[{
		                            ""IsDeptor"":true,
		                            ""AccountNumber"":""1.10.1.43"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""997"",
		                            ""Amount"":30,
		                            ""Comment"":""سند اول""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""1.10068.2"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":10,
		                            ""Comment"":""سند دوم""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""202.10.1.9"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":20,
		                            ""Comment"":""سند سوم""
	                            }]}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_ValidSpecialWithUsernameIssueDocument()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                ""Username"":""Test"",
	                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"", 
	                            ""TransferBillNumber"":""987"",
	                            ""DocumentTitle"":""تست اولیه"",
	                            ""DocumentItem"":[{
		                            ""IsDeptor"":true,
		                            ""AccountNumber"":""1.10.1.43"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""997"",
		                            ""Amount"":30,
		                            ""Comment"":""سند اول""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""1.10068.2"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":10,
		                            ""Comment"":""سند دوم""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""202.10.1.9"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":20,
		                            ""Comment"":""سند سوم""
	                            }]}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_ValidSpecialOnlyWithUsernameIssueDocument_CreateRequestContentWithoutClient()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                ""Username"":""Test"",
	                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"", 
	                            ""TransferBillNumber"":""987"",
	                            ""DocumentTitle"":""تست اولیه"",
	                            ""DocumentItem"":[{
		                            ""IsDeptor"":true,
		                            ""AccountNumber"":""1.10.1.43"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""997"",
		                            ""Amount"":30,
		                            ""Comment"":""سند اول""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""1.10068.2"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":10,
		                            ""Comment"":""سند دوم""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""202.10.1.9"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":20,
		                            ""Comment"":""سند سوم""
	                            }]}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
        
            Assert.DoesNotContain("client", DispatcherMessage.X_Www_Form_Urlencoded_Content.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_ValidSpecialWithUsernamePasswordCurrentBranchClientIssueDocument_CreateRequestContentWithClient()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                ""Username"":""Test"",
                                ""Password"":""Test"",
                                ""CurrentBranch"":""Test"",
                                ""Client"":""Test"",
	                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"", 
	                            ""TransferBillNumber"":""987"",
	                            ""DocumentTitle"":""تست اولیه"",
	                            ""DocumentItem"":[{
		                            ""IsDeptor"":true,
		                            ""AccountNumber"":""1.10.1.43"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""997"",
		                            ""Amount"":30,
		                            ""Comment"":""سند اول""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""1.10068.2"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":10,
		                            ""Comment"":""سند دوم""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""202.10.1.9"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":20,
		                            ""Comment"":""سند سوم""
	                            }]}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("client", DispatcherMessage.X_Www_Form_Urlencoded_Content.Replace('"', ' '));
        }
        [Fact]
        public async Task EmptyTransactionId_SpecialIssuDocument_ThrowMediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""TransactionId"":"""", 
	                            ""TransferBillNumber"":""987"",
	                            ""DocumentTitle"":""تست اولیه"",
	                            ""DocumentItem"":[{
		                            ""IsDeptor"":true,
		                            ""AccountNumber"":""1.10.1.43"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""997"",
		                            ""Amount"":30,
		                            ""Comment"":""سند اول""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""1.10068.2"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":10,
		                            ""Comment"":""سند دوم""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""202.10.1.9"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":20,
		                            ""Comment"":""سند سوم""
	                            }]}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task EmptyDocumentTitle_SpecialIssuDocument_ThrowMediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"", 
	                            ""TransferBillNumber"":""987"",
	                            ""DocumentTitle"":"""",
	                            ""DocumentItem"":[{
		                            ""IsDeptor"":true,
		                            ""AccountNumber"":""1.10.1.43"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""997"",
		                            ""Amount"":30,
		                            ""Comment"":""سند اول""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""1.10068.2"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":10,
		                            ""Comment"":""سند دوم""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""202.10.1.9"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":20,
		                            ""Comment"":""سند سوم""
	                            }]}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task EmptyDocumentItem_SpecialIssuDocument_ThrowMediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"", 
	                            ""TransferBillNumber"":""987"",
	                            ""DocumentTitle"":""تست اولیه"",
	                            ""DocumentItem"":[]}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task incorrecDocumentItemsSum_SpecialIssuDocument_ThrowMediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"", 
	                            ""TransferBillNumber"":""987"",
	                            ""DocumentTitle"":""یک سند تستی"",
	                            ""DocumentItem"":[{
		                            ""IsDeptor"":true,
		                            ""AccountNumber"":""1.10.1.43"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""997"",
		                            ""Amount"":30,
		                            ""Comment"":""سند اول""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""1.10068.2"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":20,
		                            ""Comment"":""سند دوم""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""202.10.1.9"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":20,
		                            ""Comment"":""سند سوم""
	                            }]}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task incorrecBranchCodeForTopicType_SpecialIssuDocument_ThrowMediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"", 
	                            ""TransferBillNumber"":""987"",
	                            ""DocumentTitle"":""یک سند تستی"",
	                            ""DocumentItem"":[{
		                            ""IsDeptor"":true,
		                            ""AccountNumber"":""1.10.1.43"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""997"",
		                            ""Amount"":30,
		                            ""Comment"":""سند اول""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""1.10068.2"",
		                            ""DocumentItemType"":""TOPIC"",
		                            ""BranchCode"":"""",
		                            ""Amount"":10,
		                            ""Comment"":""سند دوم""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""202.10.1.9"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":20,
		                            ""Comment"":""سند سوم""
	                            }]}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task EmptyComment_SpecialIssuDocument_ThrowMediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"", 
	                            ""TransferBillNumber"":""987"",
	                            ""DocumentTitle"":""یک سند تستی"",
	                            ""DocumentItem"":[{
		                            ""IsDeptor"":true,
		                            ""AccountNumber"":""1.10.1.43"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""997"",
		                            ""Amount"":30,
		                            ""Comment"":""سند اول""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""1.10068.2"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":"""",
		                            ""Amount"":10,
		                            ""Comment"":""""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""202.10.1.9"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":20,
		                            ""Comment"":""سند سوم""
	                            }]}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task EmptyAccountNumber_SpecialIssuDocument_ThrowMediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"", 
	                            ""TransferBillNumber"":""987"",
	                            ""DocumentTitle"":""یک سند تستی"",
	                            ""DocumentItem"":[{
		                            ""IsDeptor"":true,
		                            ""AccountNumber"":"""",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""997"",
		                            ""Amount"":30,
		                            ""Comment"":""سند اول""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""1.10068.2"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":"""",
		                            ""Amount"":10,
		                            ""Comment"":""سند دوم""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""202.10.1.9"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":20,
		                            ""Comment"":""سند سوم""
	                            }]}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_InvalidaDataForSpecialIssueDocument_getDE_28FromCore()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"", 
	                            ""TransferBillNumber"":""987"",
	                            ""DocumentTitle"":""تست اولیه"",
	                            ""DocumentItem"":[{
		                            ""IsDeptor"":true,
		                            ""AccountNumber"":""1.10.1.43"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""997"",
		                            ""Amount"":30,
		                            ""Comment"":""سند اول""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""1.10068.2"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":10,
		                            ""Comment"":""سند دوم""
	                            },
	                            {
		                            ""IsDeptor"":false,
		                            ""AccountNumber"":""202.10.1.9"",
		                            ""DocumentItemType"":""DEPOSIT"",
		                            ""BranchCode"":""10"",
		                            ""Amount"":20,
		                            ""Comment"":""سند سوم""
	                            }]}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list>
              <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                <rsCode>DE_28</rsCode>
                <transactionCode>-1</transactionCode>
                <otherValues/>
                <errorMessage>Index: 1, Size: 1</errorMessage>
                <responseTimeMillis>3385</responseTimeMillis>
                <requestDateTime>1399/08/03-17:15.27.266</requestDateTime>
                <responseDateTime>1399/08/03-17:15.30.651</responseDateTime>
              </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
            </list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("Message : Index: 1, Size: 1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        // OLD ISSUE DOCUMENT 
        [Fact]
        public async Task Mediator_ValidDataForIssueDocument_success()
        {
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
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list><com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                            <depositNumber>1.31.10000002.4</depositNumber>
                            <depositIBAN>**********</depositIBAN>
                            <currentAmount>912356410</currentAmount>
                            <currentWithdrawableAmount>912356410</currentWithdrawableAmount>
                            <rsCode>DE_01</rsCode>
                            <transactionCode>0.0.0.0:8080$692_1604851061749_admin_10.20.11.112_100</transactionCode>
                            <otherValues>
                              <entry>
                                <string>documentNumber</string>
                                <string>1-99-1-IRR-1901388</string>
                              </entry>
                            </otherValues>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>8002</responseTimeMillis>
                            <requestDateTime>1399/08/18-19:27.35.556</requestDateTime>
                            <responseDateTime>1399/08/18-19:27.43.558</responseDateTime>
                          </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                          <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                            <depositNumber>1.10.1.43</depositNumber>
                            <depositIBAN>**********</depositIBAN>
                            <currentAmount>24401223</currentAmount>
                            <currentWithdrawableAmount>24401223</currentWithdrawableAmount>
                            <rsCode>DE_01</rsCode>
                            <transactionCode>0.0.0.0:8080$692_1604851061749_admin_10.20.11.112_100</transactionCode>
                            <otherValues>
                              <entry>
                                <string>documentNumber</string>
                                <string>1-99-1-IRR-1901388</string>
                              </entry>
                            </otherValues>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>8002</responseTimeMillis>
                            <requestDateTime>1399/08/18-19:27.35.556</requestDateTime>
                            <responseDateTime>1399/08/18-19:27.43.558</responseDateTime>
                          </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                          <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                            <depositNumber>1.10.1.45</depositNumber>
                            <depositIBAN>**********</depositIBAN>
                            <currentAmount>463942955</currentAmount>
                            <currentWithdrawableAmount>463942955</currentWithdrawableAmount>
                            <rsCode>DE_01</rsCode>
                            <transactionCode>0.0.0.0:8080$692_1604851061749_admin_10.20.11.112_100</transactionCode>
                            <otherValues>
                              <entry>
                                <string>documentNumber</string>
                                <string>1-99-1-IRR-1901388</string>
                              </entry>
                            </otherValues>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>8002</responseTimeMillis>
                            <requestDateTime>1399/08/18-19:27.35.556</requestDateTime>
                            <responseDateTime>1399/08/18-19:27.43.558</responseDateTime>
                          </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO></list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_ValidDataWithUsernameForIssueDocument_success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"": ""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",
                             ""Username"":""Test"",                            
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
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list><com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                            <depositNumber>1.31.10000002.4</depositNumber>
                            <depositIBAN>**********</depositIBAN>
                            <currentAmount>912356410</currentAmount>
                            <currentWithdrawableAmount>912356410</currentWithdrawableAmount>
                            <rsCode>DE_01</rsCode>
                            <transactionCode>0.0.0.0:8080$692_1604851061749_admin_10.20.11.112_100</transactionCode>
                            <otherValues>
                              <entry>
                                <string>documentNumber</string>
                                <string>1-99-1-IRR-1901388</string>
                              </entry>
                            </otherValues>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>8002</responseTimeMillis>
                            <requestDateTime>1399/08/18-19:27.35.556</requestDateTime>
                            <responseDateTime>1399/08/18-19:27.43.558</responseDateTime>
                          </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                          <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                            <depositNumber>1.10.1.43</depositNumber>
                            <depositIBAN>**********</depositIBAN>
                            <currentAmount>24401223</currentAmount>
                            <currentWithdrawableAmount>24401223</currentWithdrawableAmount>
                            <rsCode>DE_01</rsCode>
                            <transactionCode>0.0.0.0:8080$692_1604851061749_admin_10.20.11.112_100</transactionCode>
                            <otherValues>
                              <entry>
                                <string>documentNumber</string>
                                <string>1-99-1-IRR-1901388</string>
                              </entry>
                            </otherValues>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>8002</responseTimeMillis>
                            <requestDateTime>1399/08/18-19:27.35.556</requestDateTime>
                            <responseDateTime>1399/08/18-19:27.43.558</responseDateTime>
                          </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                          <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                            <depositNumber>1.10.1.45</depositNumber>
                            <depositIBAN>**********</depositIBAN>
                            <currentAmount>463942955</currentAmount>
                            <currentWithdrawableAmount>463942955</currentWithdrawableAmount>
                            <rsCode>DE_01</rsCode>
                            <transactionCode>0.0.0.0:8080$692_1604851061749_admin_10.20.11.112_100</transactionCode>
                            <otherValues>
                              <entry>
                                <string>documentNumber</string>
                                <string>1-99-1-IRR-1901388</string>
                              </entry>
                            </otherValues>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>8002</responseTimeMillis>
                            <requestDateTime>1399/08/18-19:27.35.556</requestDateTime>
                            <responseDateTime>1399/08/18-19:27.43.558</responseDateTime>
                          </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO></list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_ValidDataOnlyWithUsernameIssueDocument_CreateRequestContentWithoutClient()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"": ""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",
                            ""Username"":""Test"",                            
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
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.DoesNotContain("client", DispatcherMessage.X_Www_Form_Urlencoded_Content.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_ValidDataWithUsernamePasswordCurrentBranchClientIssueDocument_CreateRequestContentWithClient()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"": ""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",
                            ""Username"":""Test"",
                            ""Password"":""Test"",
                            ""CurrentBranch"":""Test"",
                            ""Client"":""Test"",                            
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
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("client", DispatcherMessage.X_Www_Form_Urlencoded_Content.Replace('"', ' '));
        }

        [Fact]
        public async Task InvalidTransactionIdFormat_OldIssueDocument_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"": ""C5196-dfgdfg"",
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
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task InvalidTransactionIdFormat_OldIssueDocument_CIFAUththrowsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"": ""C5196-dfgdfg"",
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
            DispatcherMessage.AuthSchema = ServiceBus.ApiGateway.Core.Business.Enums.AuthenticationSchema.CIF.ToSafeString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains(@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                 <faultcode>ns0:Server</faultcode>
                                 <faultstring>com.sepah.entities.model.GateException</faultstring>
                                 <detail>
                                    <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                       <description>شناسه ي تراکنش صحیح نمی باشد</description>
                                       <errorCode>UNSUCCESSFUL</errorCode>
                                    </ns0:GateException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>", DispatcherMessage.EndPointResponse);
        }

        [Fact]
        public async Task Mediator_ValidDataForIssueDocument_Unsuccess()
        {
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
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("Message : شناسه سرفصل نادرست است", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task EmptySourceAccountNumber_ForIssueDocument_throwMediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"": ""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",
                            ""TransferBillNumber"":""1000643"",
                            ""SourceAccount"":"""",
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
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task EmptySourceAmount_ForIssueDocument_throwMediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"": ""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",
                            ""TransferBillNumber"":""1000643"",
                            ""SourceAccount"":""1.31.10000002.4"",
                            ""DocumentItemType"":""Deposit"",
                            ""SourceAmount"":,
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
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task SumCreditorAmount_ForIssueDocument_throwMediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"": ""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",
                            ""TransferBillNumber"":""1000643"",
                            ""SourceAccount"":""1.31.10000002.4"",
                            ""DocumentItemType"":""Deposit"",
                            ""SourceAmount"":100,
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
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
        // generalVo 

        // mediator in Middle of service 
        [Fact]
        public async Task ValidData_ExtraVauleModel_succeess()
        {
            DispatcherMessage.MediatorIndex = 2;
            DispatcherMessage.SetExtraValue("IssueModel", @"{""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",""TransferBillNumber"":null,""SourceAccount"":""1.10.1.43"",""SourceAmount"":200000,""BranchCode"":""1"",""DocumentItemType"":""Deposit"",""TransactionKind"":10002,""Creditors"":[{""DestinationAccount"":""209343"",""DestinationAmount"":200000,""BranchCode"":""1"",""DocumentItemType"":""Topic""}]}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list>
                      <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                        <depositNumber>1.10.1.43</depositNumber>
                        <depositIBAN>**********</depositIBAN>
                        <currentAmount>24201223</currentAmount>
                        <currentWithdrawableAmount>24201223</currentWithdrawableAmount>
                        <rsCode>DE_01</rsCode>
                        <transactionCode>0.0.0.0:8080$920_1604933395507_admin_10.20.11.112_100</transactionCode>
                        <otherValues>
                          <entry>
                            <string>documentNumber</string>
                            <string>1-99-1-IRR-1901705</string>
                          </entry>
                        </otherValues>
                        <errorMessage></errorMessage>
                        <responseTimeMillis>2480</responseTimeMillis>
                        <requestDateTime>1399/08/19-18:19.54.415</requestDateTime>
                        <responseDateTime>1399/08/19-18:19.56.895</responseDateTime>
                      </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
                    </list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            string docNumberInExtraValue = "1-99-1-IRR-1901705";
            string paymentResult = @"{""ActualAmount"":""24201223"",""AvailableAmount"":""24201223"",""ResponseDateTime"":""1399/08/19-18:19.56.895""}";
            Assert.True(docNumberInExtraValue == DispatcherMessage.GetExtraValue<string>("DocumentNumber"));
            Assert.True(DispatcherMessage.GetExtraValue<string>("BillPaymentResult") == paymentResult);

        }


    }
}
