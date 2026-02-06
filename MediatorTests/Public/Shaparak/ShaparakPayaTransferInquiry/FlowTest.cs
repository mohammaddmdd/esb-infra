//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using ServiceBus.ApiGateway.Core.Business.Mediator;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using ServiceBus.ApiGateway.Core.Business.Models;
//using ServiceBus.ApiGateway.Core.Business.TransactionModels;
//using UnitTest.Infrastructure;
//using Xunit;

//namespace MediatorTests.Public.Shaparak.ShaparakPayaTransferInquiry
//{
//    public class FlowTest : MediatorInitializer<Mediator.Core.MatchingNationalCodeAndMobileNumber.Start.Mediator>
//    {
//        public Mediator.Shaparak.PayaTransferInquiry.Start.Mediator ShaparakStart =>
//            (Mediator.Shaparak.PayaTransferInquiry.Start.Mediator)Activator.CreateInstance(typeof(Mediator.Shaparak.PayaTransferInquiry.Start.Mediator));
//        public Mediator.Core.GetDepositInfoByIban.Mediator GetDepositNumberByIban =>
//            (Mediator.Core.GetDepositInfoByIban.Mediator)Activator.CreateInstance(typeof(Mediator.Core.GetDepositInfoByIban.Mediator));
//        public Mediator.Core.GetPayaTransferList.Mediator PayaInquiry =>
//           (Mediator.Core.GetPayaTransferList.Mediator)Activator.CreateInstance(typeof(Mediator.Core.GetPayaTransferList.Mediator));
//        public Mediator.BTM.GetFilteredPayaTransactionList.Mediator GetFilteredPayaTransactionList =>
//          (Mediator.BTM.GetFilteredPayaTransactionList.Mediator)Activator.CreateInstance(typeof(Mediator.BTM.GetFilteredPayaTransactionList.Mediator));
//        public Mediator.Shaparak.PayaTransferInquiry.End.Mediator ShaparakEnd =>
//           (Mediator.Shaparak.PayaTransferInquiry.End.Mediator)Activator.CreateInstance(typeof(Mediator.Shaparak.PayaTransferInquiry.End.Mediator));


//        [Fact]
//        public async Task PayaTransferInquiry_WhenInputDataIsValid_ReturnNullErrorObject()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
//                'sourceIbans': [
//                'IR560570020104000010068001'
//                ],
//                'transferType': 0,
//                'fromTransferDate': 1591463566000,
//                'toTransferDate': 1599963566000,
//                'fromRegistrationDate': 1591263566000,
//                'toRegistrationDate': 1599963566000,
//                'trackingNumbers': [
//                '121212'
//                ],
//                'referenceNumbers': [
//                ],
//                'transactionIds': [
//               '139905080572705174'
//                ],
//                'status': 0,
//                'fromAmount': 0,
//                'toAmount': 99999,
//                'destinationIbans': [
//                ''
//                ]
//               }");
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            await GetDepositNumberByIban.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo>
//  <currencyVOs>
//    <com.fanap.business.deposit.service.valueobjects.CurrencyVO>
//      <currencyName>ريال</currencyName>
//      <currencyISOCode>364</currencyISOCode>
//      <currencySwiftCode>IRR</currencySwiftCode>
//    </com.fanap.business.deposit.service.valueobjects.CurrencyVO>
//  </currencyVOs>
//  <depositName>سپرده حقيقي سپرده قرض الحسنه پس انداز ريالي ريالي ميترا فلاح زاده</depositName>
//  <depositNumber>201.40.10068.1</depositNumber>
//  <depositType>
//    <number>40</number>
//    <title>سپرده قرض الحسنه پس انداز ريالي</title>
//    <depositTypeKind>4</depositTypeKind>
//    <isSpecial>false</isSpecial>
//    <withdrawRight>true</withdrawRight>
//    <depositRight>true</depositRight>
//    <canOverWithdraw>false</canOverWithdraw>
//    <hasSupporter>true</hasSupporter>
//    <canOpenDeposit>true</canOpenDeposit>
//    <isExternal>false</isExternal>
//    <parentNumber>4</parentNumber>
//    <rsCode>-1</rsCode>
//    <transactionCode>-1</transactionCode>
//    <otherValues/>
//    <errorMessage></errorMessage>
//    <responseTimeMillis>0</responseTimeMillis>
//    <requestId></requestId>
//  </depositType>
//  <customerRelationInfos>
//    <com.fanap.business.deposit.service.valueobjects.CustomerRelationInfoVO>
//      <customerName>ميترا فلاح زاده</customerName>
//      <customerNumber>10068</customerNumber>
//      <portion>100</portion>
//      <type>صاحب سپرده و امضاء</type>
//      <typeCode>depositOwnerAndSignerRelationType</typeCode>
//      <signType>ثابت</signType>
//    </com.fanap.business.deposit.service.valueobjects.CustomerRelationInfoVO>
//  </customerRelationInfos>
//  <withdrawTools>
//    <com.fanap.domain.shared.CategoryElement>
//      <value>دستور پرداخت</value>
//      <id>0</id>
//      <version>0</version>
//    </com.fanap.domain.shared.CategoryElement>
//    <com.fanap.domain.shared.CategoryElement>
//      <value>کارت</value>
//      <id>0</id>
//      <version>0</version>
//    </com.fanap.domain.shared.CategoryElement>
//    <com.fanap.domain.shared.CategoryElement>
//      <value>سند داخلي</value>
//      <id>0</id>
//      <version>0</version>
//    </com.fanap.domain.shared.CategoryElement>
//  </withdrawTools>
//  <withdrawToolsElements>
//    <com.fanap.domain.shared.ConstantCategoryElement>
//      <code>orderedPaymentTool</code>
//      <value>دستور پرداخت</value>
//      <id>0</id>
//      <version>0</version>
//    </com.fanap.domain.shared.ConstantCategoryElement>
//    <com.fanap.domain.shared.ConstantCategoryElement>
//      <code>cardTool</code>
//      <value>کارت</value>
//      <id>0</id>
//      <version>0</version>
//    </com.fanap.domain.shared.ConstantCategoryElement>
//    <com.fanap.domain.shared.ConstantCategoryElement>
//      <code>internalDocumentTool</code>
//      <value>سند داخلي</value>
//      <id>0</id>
//      <version>0</version>
//    </com.fanap.domain.shared.ConstantCategoryElement>
//  </withdrawToolsElements>
//  <rsCode>DE_01</rsCode>
//  <transactionCode>-1</transactionCode>
//  <otherValues>
//    <entry>
//      <string>depositOpeningDate</string>
//      <string>1397/08/30</string>
//    </entry>
//    <entry>
//      <string>depositIsReal</string>
//      <string>true</string>
//    </entry>
//    <entry>
//      <string>depositSerialNumber</string>
//      <string>1</string>
//    </entry>
//    <entry>
//      <string>depositBranchCode</string>
//      <string>201</string>
//    </entry>
//    <entry>
//      <string>iban</string>
//      <string>IR560570020104000010068001</string>
//    </entry>
//    <entry>
//      <string>mainCustomerNumber</string>
//      <string>10068</string>
//    </entry>
//    <entry>
//      <string>fullHolderCustomerNumber</string>
//      <string>10068</string>
//    </entry>
//  </otherValues>
//  <errorMessage></errorMessage>
//  <responseTimeMillis>2668</responseTimeMillis>
//  <requestDateTime>1399/05/13-18:44.01.714</requestDateTime>
//  <responseDateTime>1399/05/13-18:44.04.382</responseDateTime>
//</com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo>";
//            await GetDepositNumberByIban.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.Transactions = new CustomList<ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction>();
//            DispatcherMessage.ClientId = 5163;
//            await PayaInquiry.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<list>
//  <com.fanap.ach.classes.OrderPack>
//    <endNew>139905080572705174</endNew>
//    <execDate>1399/05/08</execDate>
//    <amount>20</amount>
//    <bank>TTBIIRTHXXX</bank>
//    <state>registered</state>
//    <datetime>1399/05/08-10:35.14.978</datetime>
//    <branchId>0</branchId>
//  </com.fanap.ach.classes.OrderPack>
//</list>";
//            await PayaInquiry.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            await GetFilteredPayaTransactionList.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"{'RsCode':1,'Message':'عمليات با موفقيت انجام شد','IsSuccess':true,'ResultData':[{'transaction':{'ardTransactions':[],'issueTransactions':[],'assuranceTransactions':[],'billChargeTransactions':[],'chargingTransactions':[],'payaTransactions':[],'satnaTransactions':[],'chequeWithrawTransactions':[],'assuranceEditTransactions':[],'installmentPaymentTransactions':[],'reverseJobInfos':[],'transactionId':'C5163-Ee76ccad6445c4bcdabf0311d58efac98-2822','clientId':5163,'transactionDate':'2020-08-01T17:43:26.6410384','skipFailedReverse':false,'irreversible':false,'paymentTimeout':null,'insertDate':'2020-08-01T17:43:26.6408748'},'transferMoneyBillNumber':null,'endToEndId':'139905110572705308','customerNumber':null,'destinationIBAN':'IR530220170001010000464001','nationalCode':'3860629824','amount':'20','sourceDepositNumber':'IR560570020104000010068001','depositIBAN':null,'transactionCode':'0.0.0.0:8080$964_1596287627302_admin_10.20.11.112_100','specialNumber':null,'fullName':'مالک سهرده تستی','accountType':null,'destAccount':null,'shaparakTrackingNumber':'121212','shaparakReferenceNumber':null,'errorCode':'ACH_01','isAutoVerify':true,'id':728,'transactionId':'C5163-Ee76ccad6445c4bcdabf0311d58efac98-2822','isSuccess':true,'transactionType':10006,'flowIndex':0,'requestZone':0,'rsCode':1,'message':'','createDateTime':'2020-08-01T17:43:53.095','insertDate':'2020-08-01T17:43:26.641493'},{'transaction':{'ardTransactions':[],'issueTransactions':[],'assuranceTransactions':[],'billChargeTransactions':[],'chargingTransactions':[],'payaTransactions':[],'satnaTransactions':[],'chequeWithrawTransactions':[],'assuranceEditTransactions':[],'installmentPaymentTransactions':[],'reverseJobInfos':[],'transactionId':'C5163-E31dd743bb47c42d3860842c9fd742885-2452','clientId':5163,'transactionDate':'2020-08-03T11:28:35.1272345','skipFailedReverse':false,'irreversible':false,'paymentTimeout':null,'insertDate':'2020-08-03T11:28:35.1272279'},'transferMoneyBillNumber':null,'endToEndId':'139905130572705406','customerNumber':null,'destinationIBAN':'IR530220170001010000464001','nationalCode':'3860629824','amount':'20','sourceDepositNumber':'IR560570020104000010068001','depositIBAN':null,'transactionCode':'0.0.0.0:8080$583_1596437923406_admin_10.20.11.112_100','specialNumber':null,'fullName':'مالک سهرده تستی','accountType':null,'destAccount':null,'shaparakTrackingNumber':'121212','shaparakReferenceNumber':null,'errorCode':'ACH_01','isAutoVerify':true,'id':729,'transactionId':'C5163-E31dd743bb47c42d3860842c9fd742885-2452','isSuccess':true,'transactionType':10006,'flowIndex':0,'requestZone':0,'rsCode':1,'message':'','createDateTime':'2020-08-03T11:29:04.243','insertDate':'2020-08-03T11:28:35.1275476'}]}";
//            await GetFilteredPayaTransactionList.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            await ShaparakEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"errors:null", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenInputDataIsInvalid_ReturnNullTransactionId()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
//                'sourceIbans': [
//                'IR560570020104000010068001'
//                ],
//                'transferType': 0,
//                'fromTransferDate': 1591463566000,
//                'toTransferDate': 1599963566000,
//                'fromRegistrationDate': 1591263566000,
//                'toRegistrationDate': 1599963566000,
//                'trackingNumbers': [
//                '121212'
//                ],
//                'referenceNumbers': [
//                ],
//                'transactionIds': [
//               '139905080572705174'
//                ],
//                'status': 0,
//                'fromAmount': 0,
//                'toAmount': 99999,
//                'destinationIbans': [
//                'IR530220171231010000464001'
//                ]
//               }");
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            await GetDepositNumberByIban.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo>
//  <currencyVOs>
//    <com.fanap.business.deposit.service.valueobjects.CurrencyVO>
//      <currencyName>ريال</currencyName>
//      <currencyISOCode>364</currencyISOCode>
//      <currencySwiftCode>IRR</currencySwiftCode>
//    </com.fanap.business.deposit.service.valueobjects.CurrencyVO>
//  </currencyVOs>
//  <depositName>سپرده حقيقي سپرده قرض الحسنه پس انداز ريالي ريالي ميترا فلاح زاده</depositName>
//  <depositNumber>201.40.10068.1</depositNumber>
//  <depositType>
//    <number>40</number>
//    <title>سپرده قرض الحسنه پس انداز ريالي</title>
//    <depositTypeKind>4</depositTypeKind>
//    <isSpecial>false</isSpecial>
//    <withdrawRight>true</withdrawRight>
//    <depositRight>true</depositRight>
//    <canOverWithdraw>false</canOverWithdraw>
//    <hasSupporter>true</hasSupporter>
//    <canOpenDeposit>true</canOpenDeposit>
//    <isExternal>false</isExternal>
//    <parentNumber>4</parentNumber>
//    <rsCode>-1</rsCode>
//    <transactionCode>-1</transactionCode>
//    <otherValues/>
//    <errorMessage></errorMessage>
//    <responseTimeMillis>0</responseTimeMillis>
//    <requestId></requestId>
//  </depositType>
//  <customerRelationInfos>
//    <com.fanap.business.deposit.service.valueobjects.CustomerRelationInfoVO>
//      <customerName>ميترا فلاح زاده</customerName>
//      <customerNumber>10068</customerNumber>
//      <portion>100</portion>
//      <type>صاحب سپرده و امضاء</type>
//      <typeCode>depositOwnerAndSignerRelationType</typeCode>
//      <signType>ثابت</signType>
//    </com.fanap.business.deposit.service.valueobjects.CustomerRelationInfoVO>
//  </customerRelationInfos>
//  <withdrawTools>
//    <com.fanap.domain.shared.CategoryElement>
//      <value>دستور پرداخت</value>
//      <id>0</id>
//      <version>0</version>
//    </com.fanap.domain.shared.CategoryElement>
//    <com.fanap.domain.shared.CategoryElement>
//      <value>کارت</value>
//      <id>0</id>
//      <version>0</version>
//    </com.fanap.domain.shared.CategoryElement>
//    <com.fanap.domain.shared.CategoryElement>
//      <value>سند داخلي</value>
//      <id>0</id>
//      <version>0</version>
//    </com.fanap.domain.shared.CategoryElement>
//  </withdrawTools>
//  <withdrawToolsElements>
//    <com.fanap.domain.shared.ConstantCategoryElement>
//      <code>orderedPaymentTool</code>
//      <value>دستور پرداخت</value>
//      <id>0</id>
//      <version>0</version>
//    </com.fanap.domain.shared.ConstantCategoryElement>
//    <com.fanap.domain.shared.ConstantCategoryElement>
//      <code>cardTool</code>
//      <value>کارت</value>
//      <id>0</id>
//      <version>0</version>
//    </com.fanap.domain.shared.ConstantCategoryElement>
//    <com.fanap.domain.shared.ConstantCategoryElement>
//      <code>internalDocumentTool</code>
//      <value>سند داخلي</value>
//      <id>0</id>
//      <version>0</version>
//    </com.fanap.domain.shared.ConstantCategoryElement>
//  </withdrawToolsElements>
//  <rsCode>DE_01</rsCode>
//  <transactionCode>-1</transactionCode>
//  <otherValues>
//    <entry>
//      <string>depositOpeningDate</string>
//      <string>1397/08/30</string>
//    </entry>
//    <entry>
//      <string>depositIsReal</string>
//      <string>true</string>
//    </entry>
//    <entry>
//      <string>depositSerialNumber</string>
//      <string>1</string>
//    </entry>
//    <entry>
//      <string>depositBranchCode</string>
//      <string>201</string>
//    </entry>
//    <entry>
//      <string>iban</string>
//      <string>IR560570020104000010068001</string>
//    </entry>
//    <entry>
//      <string>mainCustomerNumber</string>
//      <string>10068</string>
//    </entry>
//    <entry>
//      <string>fullHolderCustomerNumber</string>
//      <string>10068</string>
//    </entry>
//  </otherValues>
//  <errorMessage></errorMessage>
//  <responseTimeMillis>6427</responseTimeMillis>
//  <requestDateTime>1399/05/19-11:40.45.745</requestDateTime>
//  <responseDateTime>1399/05/19-11:40.52.172</responseDateTime>
//</com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo>
//";
//            await GetDepositNumberByIban.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            await PayaInquiry.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<list/>";
//            await PayaInquiry.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            await GetFilteredPayaTransactionList.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"{'RsCode':1,'Message':'عمليات با موفقيت انجام شد','IsSuccess':true,'ResultData':[{'transaction':{'ardTransactions':[],'issueTransactions':[],'assuranceTransactions':[],'billChargeTransactions':[],'chargingTransactions':[],'payaTransactions':[],'satnaTransactions':[],'chequeWithrawTransactions':[],'assuranceEditTransactions':[],'installmentPaymentTransactions':[],'reverseJobInfos':[],'transactionId':'C5163-Ee76ccad6445c4bcdabf0311d58efac98-2822','clientId':5163,'transactionDate':'2020-08-01T17:43:26.6410384','skipFailedReverse':false,'irreversible':false,'paymentTimeout':null,'insertDate':'2020-08-01T17:43:26.6408748'},'transferMoneyBillNumber':null,'endToEndId':'139905110572705308','customerNumber':null,'destinationIBAN':'IR530220170001010000464001','nationalCode':'3860629824','amount':'20','sourceDepositNumber':'IR560570020104000010068001','depositIBAN':null,'transactionCode':'0.0.0.0:8080$964_1596287627302_admin_10.20.11.112_100','specialNumber':null,'fullName':'مالک سهرده تستی','accountType':null,'destAccount':null,'shaparakTrackingNumber':'121212','shaparakReferenceNumber':null,'errorCode':'ACH_01','isAutoVerify':true,'id':728,'transactionId':'C5163-Ee76ccad6445c4bcdabf0311d58efac98-2822','isSuccess':true,'transactionType':10006,'flowIndex':0,'requestZone':0,'rsCode':1,'message':'','createDateTime':'2020-08-01T17:43:53.095','insertDate':'2020-08-01T17:43:26.641493'},{'transaction':{'ardTransactions':[],'issueTransactions':[],'assuranceTransactions':[],'billChargeTransactions':[],'chargingTransactions':[],'payaTransactions':[],'satnaTransactions':[],'chequeWithrawTransactions':[],'assuranceEditTransactions':[],'installmentPaymentTransactions':[],'reverseJobInfos':[],'transactionId':'C5163-E31dd743bb47c42d3860842c9fd742885-2452','clientId':5163,'transactionDate':'2020-08-03T11:28:35.1272345','skipFailedReverse':false,'irreversible':false,'paymentTimeout':null,'insertDate':'2020-08-03T11:28:35.1272279'},'transferMoneyBillNumber':null,'endToEndId':'139905130572705406','customerNumber':null,'destinationIBAN':'IR530220170001010000464001','nationalCode':'3860629824','amount':'20','sourceDepositNumber':'IR560570020104000010068001','depositIBAN':null,'transactionCode':'0.0.0.0:8080$583_1596437923406_admin_10.20.11.112_100','specialNumber':null,'fullName':'مالک سهرده تستی','accountType':null,'destAccount':null,'shaparakTrackingNumber':'121212','shaparakReferenceNumber':null,'errorCode':'ACH_01','isAutoVerify':true,'id':729,'transactionId':'C5163-E31dd743bb47c42d3860842c9fd742885-2452','isSuccess':true,'transactionType':10006,'flowIndex':0,'requestZone':0,'rsCode':1,'message':'','createDateTime':'2020-08-03T11:29:04.243','insertDate':'2020-08-03T11:28:35.1275476'},{'transaction':{'ardTransactions':[],'issueTransactions':[],'assuranceTransactions':[],'billChargeTransactions':[],'chargingTransactions':[],'payaTransactions':[],'satnaTransactions':[],'chequeWithrawTransactions':[],'assuranceEditTransactions':[],'installmentPaymentTransactions':[],'reverseJobInfos':[],'transactionId':'C5163-E3850554a836f42e4adec4c7f2a198fd9-2597','clientId':5163,'transactionDate':'2020-08-04T16:08:41.2323179','skipFailedReverse':false,'irreversible':false,'paymentTimeout':null,'insertDate':'2020-08-04T16:08:41.2323133'},'transferMoneyBillNumber':null,'endToEndId':null,'customerNumber':null,'destinationIBAN':'IR530220170001015543464001','nationalCode':'3860629824','amount':'20','sourceDepositNumber':'IR560570020104000010068001','depositIBAN':null,'transactionCode':'-1','specialNumber':null,'fullName':'مالک سهرده تستی','accountType':null,'destAccount':null,'shaparakTrackingNumber':'121212','shaparakReferenceNumber':'87456225448745123456987456225448745','errorCode':'ACH_99','isAutoVerify':true,'id':730,'transactionId':'C5163-E3850554a836f42e4adec4c7f2a198fd9-2597','isSuccess':false,'transactionType':10006,'flowIndex':0,'requestZone':0,'rsCode':1119,'message':'کد کنترلی شماره شبا نامعتبر است\nکد کنترلی شماره شبا نامعتبر است','createDateTime':'2020-08-04T16:09:12.596','insertDate':'2020-08-04T16:08:41.2325094'},{'transaction':{'ardTransactions':[],'issueTransactions':[],'assuranceTransactions':[],'billChargeTransactions':[],'chargingTransactions':[],'payaTransactions':[],'satnaTransactions':[],'chequeWithrawTransactions':[],'assuranceEditTransactions':[],'installmentPaymentTransactions':[],'reverseJobInfos':[{'id':2189,'retryCount':10,'transactionId':'C3109-E9941db5ba0c347ee939fba609e749868-2561','createDateTime':'2020-08-04T16:54:05.868','insertDate':'2020-08-04T16:54:45.3998174'}],'transactionId':'C3109-E9941db5ba0c347ee939fba609e749868-2561','clientId':3109,'transactionDate':'2020-08-04T16:53:35.4414747','skipFailedReverse':false,'irreversible':false,'paymentTimeout':null,'insertDate':'2020-08-04T16:53:35.4414714'},'transferMoneyBillNumber':null,'endToEndId':null,'customerNumber':'10068','destinationIBAN':null,'nationalCode':'14005302610','amount':'1','sourceDepositNumber':'201.40.10068.1','depositIBAN':null,'transactionCode':'-1','specialNumber':'','fullName':'مائده,شکوهي مجد','accountType':'KOOTAH_MODDAT_ABER_BANK','destAccount':'IR630100004001000901011008','shaparakTrackingNumber':'','shaparakReferenceNumber':'','errorCode':'ACH_16','isAutoVerify':true,'id':734,'transactionId':'C3109-E9941db5ba0c347ee939fba609e749868-2561','isSuccess':false,'transactionType':10006,'flowIndex':0,'requestZone':0,'rsCode':1379,'message':'تاریخ تراکنش باید از تاریخ جاری به بعد باشد','createDateTime':'2020-08-04T16:54:05.864','insertDate':'2020-08-04T16:53:35.4414789'},{'transaction':{'ardTransactions':[],'issueTransactions':[],'assuranceTransactions':[],'billChargeTransactions':[],'chargingTransactions':[],'payaTransactions':[],'satnaTransactions':[],'chequeWithrawTransactions':[],'assuranceEditTransactions':[],'installmentPaymentTransactions':[],'reverseJobInfos':[],'transactionId':'C3109-Eecf8d904aa224f01b246b6c04820ba57-2563','clientId':3109,'transactionDate':'2020-08-04T16:54:45.4043084','skipFailedReverse':false,'irreversible':false,'paymentTimeout':null,'insertDate':'2020-08-04T16:54:45.404305'},'transferMoneyBillNumber':'','endToEndId':'139905140572705441','customerNumber':'10068','destinationIBAN':'IR630100004001000901011008','nationalCode':'14005302610','amount':'1','sourceDepositNumber':'201.40.10068.1','depositIBAN':'IR560570020104000010068001','transactionCode':'0.0.0.0:8080$885_1596543897972_admin_10.20.11.112_100','specialNumber':'','fullName':'مائده,شکوهي مجد','accountType':'KOOTAH_MODDAT_ABER_BANK','destAccount':'IR630100004001000901011008','shaparakTrackingNumber':'','shaparakReferenceNumber':'','errorCode':'ACH_01','isAutoVerify':true,'id':735,'transactionId':'C3109-Eecf8d904aa224f01b246b6c04820ba57-2563','isSuccess':true,'transactionType':10006,'flowIndex':0,'requestZone':0,'rsCode':1,'message':'','createDateTime':'2020-08-04T16:55:14.399','insertDate':'2020-08-04T16:54:45.4043126'},{'transaction':{'ardTransactions':[],'issueTransactions':[],'assuranceTransactions':[],'billChargeTransactions':[],'chargingTransactions':[],'payaTransactions':[],'satnaTransactions':[],'chequeWithrawTransactions':[],'assuranceEditTransactions':[],'installmentPaymentTransactions':[],'reverseJobInfos':[],'transactionId':'C3109-E4079fc4c4d8545d49af22e157eaca4a9-2637','clientId':3109,'transactionDate':'2020-08-04T17:01:18.6953233','skipFailedReverse':false,'irreversible':false,'paymentTimeout':null,'insertDate':'2020-08-04T17:01:18.6953199'},'transferMoneyBillNumber':'','endToEndId':'139905140572705442','customerNumber':'10068','destinationIBAN':'IR630100004001000901011008','nationalCode':'0017128080','amount':'10','sourceDepositNumber':'201.40.10068.1','depositIBAN':'IR560570020104000010068001','transactionCode':null,'specialNumber':'','fullName':'مائده,شکوهي مجد','accountType':null,'destAccount':'IR630100004001000901011008','shaparakTrackingNumber':'','shaparakReferenceNumber':'','errorCode':'ACH_01','isAutoVerify':true,'id':736,'transactionId':'C3109-E4079fc4c4d8545d49af22e157eaca4a9-2637','isSuccess':true,'transactionType':10006,'flowIndex':0,'requestZone':0,'rsCode':1,'message':'','createDateTime':'2020-08-04T17:01:49.101','insertDate':'2020-08-04T17:01:18.6953276'}]}";
//            await GetFilteredPayaTransactionList.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            await ShaparakEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            

//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"transactionId:null", response);
//            Assert.Contains(@"errorDescription:No record was found", response);
//        }

//        #region BadRequest
//        [Fact]
//        public async Task PayaTransferInquiry_WhenJsonFormatIsInvalid_ReturnBadRequest()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[{
//                'toAmount': 99999,
//                ]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"IsSuccess:false", response);
//            Assert.Contains(@"Invalid Json", response);
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenInputDataIsNull_ReturnBadRequest()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"IsSuccess:false", response);
//            Assert.Contains(@"Sequence contains no elements", response);
//        }

//        [Fact]
//        public async Task PayaTransferInquiry_WhenInputDataCountIsZero_ReturnBadRequest()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"IsSuccess:false", response);
//            Assert.Contains(@"Invalid Json", response);

//        }

//        [Fact]
//        public async Task PayaTransferInquiry_WhenTransferTypeIsOutOfRange_ReturnBadRequest()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[{
//                'sourceIban': 'IR690570000102000010003001',
//                'transferType': '8',
//                'transactionDate': 1533168000000,
//                'trackingNumber': '',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': '',
//                'ownerName' :'' ,
//                'ownerNationalId': '',
//                'description': ''}]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"IsSuccess:false", response);
//            Assert.Contains(@"Invalid TransferType", response);
//        }

//        [Fact]
//        public async Task PayaTransferInquiry_WhenAmountIsOutOfRange_ReturnBadRequest()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[{
//                'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '',
//                'referenceNumber': '',
//                'amount': -4,
//                'destinationIban': '',
//                'ownerName' :'' ,
//                'ownerNationalId': '',
//                'description': ''
//}]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"IsSuccess:false", response);
//            Assert.Contains(@"Invalid Amount", response);

//        }

//        [Fact]
//        public async Task PayaTransferInquiry_WhenTransactionDateIsOutOfRange_ReturnBadRequest()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[{
//                'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 'test',
//                'trackingNumber': '1116041159810000401',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//                }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"IsSuccess:false", response);
//            Assert.Contains(@"Invalid TransactionDate", response);
//        }

//        [Fact]
//        public async Task PayaTransferInquiry_WhenInputCountExceedsTheLimitation_ReturnBadRequest()
//        {
//            //Arrange
//            //The current maximum limitation is 2.
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[{
//                'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
// },
//{
//                'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '222',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
// },
//{
//                'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '333',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
// }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"IsSuccess:false", response);
//            Assert.Contains(@"The number of transactions are more than maximum allowed", response);
//        }
//        #endregion BadRequest

//        #region Mandatory
//        [Fact]
//        public async Task PayaTransferInquiry_WhenSourceIbanIsNullOrEmpty_ReturnErrorCode1()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//                'sourceIban': '',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:1", response);
//            Assert.Contains(@"ExtraData:SourceIban", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenTransferTypeIsNullOrEmpty_ReturnErrorCode1()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//                'sourceIban': 'IR690570000102000010003001',
//                'transferType': null,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:1", response);
//            Assert.Contains(@"ExtraData:TransferType", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenTrackingNumberIsNullOrEmpty_ReturnErrorCode1()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//                'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:1", response);
//            Assert.Contains(@"ExtraData:TrackingNumber", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenAmountIsNullOrEmpty_ReturnErrorCode1()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '111',
//                'referenceNumber': '',
//                'amount': null,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:1", response);
//            Assert.Contains(@"ExtraData:Amount", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenDestinationIbanIsNullOrEmpty_ReturnErrorCode1()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '111',
//                'referenceNumber': '',
//                'amount': 20,
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:1", response);
//            Assert.Contains(@"ExtraData:DestinationIban", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenOwnerNameIsNullOrEmpty_ReturnErrorCode1()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :null ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:1", response);
//            Assert.Contains(@"ExtraData:OwnerName", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenOwnerNationalIdIsNullOrEmpty_ReturnErrorCode1()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :null ,
//                'ownerNationalId': null,
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:1", response);
//            Assert.Contains(@"ExtraData:OwnerNationalId", response);
//        }
//        #endregion Mandatory

//        #region ValidateRange

//        [Fact]
//        public async Task PayaTransferInquiry_WhenLengthOfTrackingNumberIsGreaterThan64_ReturnErrorCode5()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '11132436383453948583475387458374587349857398745938745937458734957839475345',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:5", response);
//            Assert.Contains(@"ExtraData:TrackingNumber", response);
//            Assert.Contains(@"ErrorDescription:input data is wrong", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenLengthOfSourceIbanIsNot26_ReturnErrorCode5()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR6905700001020000',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '111111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:5", response);
//            Assert.Contains(@"ExtraData:SourceIban", response);
//            Assert.Contains(@"ErrorDescription:input data is wrong", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenSourceIbanIsNotStartWithIR_ReturnErrorCode5()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': '690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '111111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:5", response);
//            Assert.Contains(@"ExtraData:SourceIban", response);
//            Assert.Contains(@"ErrorDescription:input data is wrong", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenLengthOfDestinationIbanIsNot26_ReturnErrorCode5()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '111111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:5", response);
//            Assert.Contains(@"ExtraData:DestinationIban", response);
//            Assert.Contains(@"ErrorDescription:input data is wrong", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenDestinationIbanIsNotStartWithIR_ReturnErrorCode5()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '11111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': '530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:5", response);
//            Assert.Contains(@"ExtraData:DestinationIban", response);
//            Assert.Contains(@"ErrorDescription:input data is wrong", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenReferenceNumberIsNotNullAndItsLengthIsNot35_ReturnErrorCode5()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '11111',
//                'referenceNumber': '11',
//                'amount': 20,
//                'destinationIban': '530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:5", response);
//            Assert.Contains(@"ExtraData:ReferenceNumber", response);
//            Assert.Contains(@"ErrorDescription:input data is wrong", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenLengthOfOwnerNameIsGreaterThan64_ReturnErrorCode5()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '1111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'jsdhfjsdfjsdfshdfhsdhfhsdfhsdfhsdhfhsdhfshdfhsdfsdfgdsfgdsfgdgfsdgdsfgdsgdsgdsg' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:5", response);
//            Assert.Contains(@"ExtraData:OwnerName", response);
//            Assert.Contains(@"ErrorDescription:input data is wrong", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenLengthOfOwnerNationalIdIsGreaterThan64_ReturnErrorCode5()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '1111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'jsdhfjsdfjsdfshdfhsdhfhsdfhsdfhsdhfhsdhfshdfhsdfsdfgdsfgdsfgdgfsdgdsfgdsgdsgdsg' ,
//                'ownerNationalId': '12',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:5", response);
//            Assert.Contains(@"ExtraData:OwnerNationalId", response);
//            Assert.Contains(@"ErrorDescription:input data is wrong", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhentransferTypeIsNotPaya_ReturnErrorCode6()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690570000102000010003001',
//                'transferType': 1,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '1111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:6", response);
//            Assert.Contains(@"ExtraData:TransferType", response);
//            Assert.Contains(@"ErrorDescription:The requested transaction hasn't been implemented", response);
//        }
//        #endregion
//        #region ValidateIban
//        [Fact]
//        public async Task PayaTransferInquiry_WhenBankIdIsNotPasargad_ReturnErrorCode5()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690210000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530220170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:5", response);
//            Assert.Contains(@"ExtraData:SourceIban", response);
//            Assert.Contains(@"ErrorDescription:The entered SourceIban does not belong to the source bank", response);
//        }
//        [Fact]
//        public async Task PayaTransferInquiry_WhenSourceAndDestinationBankIdAreSame_ReturnErrorCode5()
//        {
//            //Arrange
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
//               [{
//             'sourceIban': 'IR690570000102000010003001',
//                'transferType': 0,
//                'transactionDate': 1533168000000,
//                'trackingNumber': '111',
//                'referenceNumber': '',
//                'amount': 20,
//                'destinationIban': 'IR530570170001010000464001',
//                'ownerName' :'تست' ,
//                'ownerNationalId': '3860629824',
//                'description': 'شرح تراکنش'
//               }]");

//            //Act
//            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            //Assert
//            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
//            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
//            Assert.Contains(@"ErrorCode:5", response);
//            Assert.Contains(@"ExtraData:DestinationIban", response);
//            Assert.Contains(@"ErrorDescription:It is not possible to transfer from the source bank to the same destination bank", response);
//        }
//        #endregion 
//    }
//}

