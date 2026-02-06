using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.BatchTransferPaya
{
    public class FlowTest : MediatorInitializer<Mediator.Core.BatchTransferPaya.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
 'FileContent':'QUNIOTkxMDA4MTAwMDAxNg0KMS4xMC4yMzA1LjEJMTAwCTcJMDEwCdi52YTbjCDYp9it2YXYr9uMCdmH2YUJSVI2MzAxMDAwMDQwMDEwMDA5MDEwMTEwMDgJMTM5OS8xMC8xMAkxDQoxLjEwLjIzMDUuMQkxMDAJNQkyMgnZhdix24zZhSDZhdmI2LPZiNuMCdmH2YUJSVI1MzAyMjAxNzAwMDEwMTAwMDA0NjQwMDEJMTM5OS8xMC8xMAkxMQ0KMS4xMC4yMzA1LjEJMTAwCTMJMjIJ2YXYsduM2YUg2YXZiNiz2YjbjAnZh9mFCUlSNTMwMjIwMTcwMDAxMDEwMDAwNDY0MDAxCTEzOTkvMTAvMDgJMTE=',
  'FileUniqueIdentifier':'ACH9910081000016',
  'TransactionId':'C5163-E1ee30fa5a2c24cadb877815cbe4aa599-2722'
    }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
  <cts>
    <com.fanap.business.ach.valueobjects.CTRequestReturnResult>
      <id>18834513190</id>
      <transferMoneyBillNumber>1</transferMoneyBillNumber>
      <endToEndId>1399101005726419066</endToEndId>
      <registerDate>1399/10/10</registerDate>
      <manualId></manualId>
      <address>محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111</address>
      <customerNumber>100</customerNumber>
      <postalCode>1111111111</postalCode>
      <mobileNumber>09126866981</mobileNumber>
      <destinationIBAN>IR630100004001000901011008</destinationIBAN>
      <transferDescription>هم</transferDescription>
      <nationalCode>0430508832</nationalCode>
      <registrantBranchCode>1</registrantBranchCode>
      <dueDate>1399/10/10</dueDate>
      <amount>7</amount>
      <sourceDepositNumber>1.10.2305.1</sourceDepositNumber>
      <senderReturnDepositNumber>1.10.2305.1</senderReturnDepositNumber>
      <registerTime>08:44.13.066</registerTime>
      <receiverFullName>علي احمدي</receiverFullName>
      <fullName>شيوا دهاطلبازا</fullName>
      <phoneNumber>09019108977</phoneNumber>
      <depositIBAN>IR330570038580011433265101</depositIBAN>
      <destinationBankCode>010</destinationBankCode>
      <destinationBankName>اداره معاملات ریالی</destinationBankName>
      <detailType>تسویه مالیاتی</detailType>
      <state>ثبت شده</state>
      <shahabCode>11111</shahabCode>
      <commissionDepositNumber>1.10.2305.1</commissionDepositNumber>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.ach.valueobjects.CTRequestReturnResult>
    <com.fanap.business.ach.valueobjects.CTRequestReturnResult>
      <id>18834513191</id>
      <transferMoneyBillNumber>11</transferMoneyBillNumber>
      <endToEndId>1399101005726419067</endToEndId>
      <registerDate>1399/10/10</registerDate>
      <manualId></manualId>
      <address>محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111</address>
      <customerNumber>100</customerNumber>
      <postalCode>1111111111</postalCode>
      <mobileNumber>09126866981</mobileNumber>
      <destinationIBAN>IR530220170001010000464001</destinationIBAN>
      <transferDescription>هم</transferDescription>
      <nationalCode>0430508832</nationalCode>
      <registrantBranchCode>1</registrantBranchCode>
      <dueDate>1399/10/10</dueDate>
      <amount>5</amount>
      <sourceDepositNumber>1.10.2305.1</sourceDepositNumber>
      <senderReturnDepositNumber>1.10.2305.1</senderReturnDepositNumber>
      <registerTime>08:44.13.066</registerTime>
      <receiverFullName>مريم موسوي</receiverFullName>
      <fullName>شيوا دهاطلبازا</fullName>
      <phoneNumber>09019108977</phoneNumber>
      <depositIBAN>IR330570038580011433265101</depositIBAN>
      <destinationBankCode>22</destinationBankCode>
      <destinationBankName>توسعه تعاون</destinationBankName>
      <detailType>تسویه مالیاتی</detailType>
      <state>ثبت شده</state>
      <shahabCode>11111</shahabCode>
      <commissionDepositNumber>1.10.2305.1</commissionDepositNumber>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.ach.valueobjects.CTRequestReturnResult>
    <com.fanap.business.ach.valueobjects.CTRequestReturnResult>
      <id>18834513192</id>
      <transferMoneyBillNumber>11</transferMoneyBillNumber>
      <endToEndId>1399101005726419068</endToEndId>
      <registerDate>1399/10/10</registerDate>
      <manualId></manualId>
      <address>محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111</address>
      <customerNumber>100</customerNumber>
      <postalCode>1111111111</postalCode>
      <mobileNumber>09126866981</mobileNumber>
      <destinationIBAN>IR530220170001010000464001</destinationIBAN>
      <transferDescription>هم</transferDescription>
      <nationalCode>0430508832</nationalCode>
      <registrantBranchCode>1</registrantBranchCode>
      <dueDate>1399/10/10</dueDate>
      <amount>3</amount>
      <sourceDepositNumber>1.10.2305.1</sourceDepositNumber>
      <senderReturnDepositNumber>1.10.2305.1</senderReturnDepositNumber>
      <registerTime>08:44.13.082</registerTime>
      <receiverFullName>مريم موسوي</receiverFullName>
      <fullName>شيوا دهاطلبازا</fullName>
      <phoneNumber>09019108977</phoneNumber>
      <depositIBAN>IR330570038580011433265101</depositIBAN>
      <destinationBankCode>22</destinationBankCode>
      <destinationBankName>توسعه تعاون</destinationBankName>
      <detailType>تسویه مالیاتی</detailType>
      <state>ثبت شده</state>
      <shahabCode>11111</shahabCode>
      <commissionDepositNumber>1.10.2305.1</commissionDepositNumber>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.ach.valueobjects.CTRequestReturnResult>
  </cts>
  <rsCode>ACH_01</rsCode>
  <transactionCode>0.0.0.0:8080$3209_1609305251958_admin_255.255.255.255_1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>9081</responseTimeMillis>
  <requestDateTime>1399/10/10-08:44.05.842</requestDateTime>
  <responseDateTime>1399/10/10-08:44.14.923</responseDateTime>
</com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_FileContentIsNullOrEmpty_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
 'FileContent':'',
  'FileUniqueIdentifier':'ACH9910081000016',
  'TransactionId':'C5163-E1ee30fa5a2c24cadb877815cbe4aa599-2722'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_FileUniqueIdentifierIsNullOrEmpty_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
 'FileContent':'QUNIOTkxMDA4MTAwMDAxNg0KMS4xMC4yMzA1LjEJMTAwCTcJMDEwCdi52YTbjCDYp9it2YXYr9uMCdmH2YUJSVI2MzAxMDAwMDQwMDEwMDA5MDEwMTEwMDgJMTM5OS8xMC8xMAkxDQoxLjEwLjIzMDUuMQkxMDAJNQkyMgnZhdix24zZhSDZhdmI2LPZiNuMCdmH2YUJSVI1MzAyMjAxNzAwMDEwMTAwMDA0NjQwMDEJMTM5OS8xMC8xMAkxMQ0KMS4xMC4yMzA1LjEJMTAwCTMJMjIJ2YXYsduM2YUg2YXZiNiz2YjbjAnZh9mFCUlSNTMwMjIwMTcwMDAxMDEwMDAwNDY0MDAxCTEzOTkvMTAvMDgJMTE=',
  'FileUniqueIdentifier':'',
  'TransactionId':'C5163-E1ee30fa5a2c24cadb877815cbe4aa599-2722'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_TransactionIdIsNullOrEmpty_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
 'FileContent':'QUNIOTkxMDA4MTAwMDAxNg0KMS4xMC4yMzA1LjEJMTAwCTcJMDEwCdi52YTbjCDYp9it2YXYr9uMCdmH2YUJSVI2MzAxMDAwMDQwMDEwMDA5MDEwMTEwMDgJMTM5OS8xMC8xMAkxDQoxLjEwLjIzMDUuMQkxMDAJNQkyMgnZhdix24zZhSDZhdmI2LPZiNuMCdmH2YUJSVI1MzAyMjAxNzAwMDEwMTAwMDA0NjQwMDEJMTM5OS8xMC8xMAkxMQ0KMS4xMC4yMzA1LjEJMTAwCTMJMjIJ2YXYsduM2YUg2YXZiNiz2YjbjAnZh9mFCUlSNTMwMjIwMTcwMDAxMDEwMDAwNDY0MDAxCTEzOTkvMTAvMDgJMTE=',
  'FileUniqueIdentifier':'ACH9910081000016',
  'TransactionId':''
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WrongFileContentFormat_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
 'FileContent':'QUNIOTkxMDA4MTAwMDAxNg0KMS4xMC4yMzA1LjEJMTAwCTcJMDEwCdi52YTbJ2YXYsduM2YUg2YXZiNizjyuuii2YjbjAnZh9mFCUlSNTMwMjIwMTcwMDxCTEzOTkvMTAvMDgJMTE',
  'FileUniqueIdentifier':'ACH9910081000016',
  'TransactionId':'C5163-E1ee30fa5a2c24cadb877815cbe4aa599-2722'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
        [Fact]
        public async Task IfPayaRecordExceededAllowedLimit_Unsuccess()
        {
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();
            mediatorOptions["MaxPayaItemAllowed"] = "2";

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
 'FileContent':'QUNIOTkxMDA4MTAwMDAxNg0KMS4xMC4yMzA1LjEJMTAwCTcJMDEwCdi52YTbjCDYp9it2YXYr9uMCdmH2YUJSVI2MzAxMDAwMDQwMDEwMDA5MDEwMTEwMDgJMTM5OS8xMC8xMAkxDQoxLjEwLjIzMDUuMQkxMDAJNQkyMgnZhdix24zZhSDZhdmI2LPZiNuMCdmH2YUJSVI1MzAyMjAxNzAwMDEwMTAwMDA0NjQwMDEJMTM5OS8xMC8xMAkxMQ0KMS4xMC4yMzA1LjEJMTAwCTMJMjIJ2YXYsduM2YUg2YXZiNiz2YjbjAnZh9mFCUlSNTMwMjIwMTcwMDAxMDEwMDAwNDY0MDAxCTEzOTkvMTAvMDgJMTE=',
  'FileUniqueIdentifier':'ACH9910081000016',
  'TransactionId':'C5163-E1ee30fa5a2c24cadb877815cbe4aa599-2722'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task IfTransactionIdHasBadFormat_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
 'FileContent':'QUNIOTkxMDA4MTAwMDAxNg0KMS4xMC4yMzA1LjEJMTAwCTcJMDEwCdi52YTbjCDYp9it2YXYr9uMCdmH2YUJSVI2MzAxMDAwMDQwMDEwMDA5MDEwMTEwMDgJMTM5OS8xMC8xMAkxDQoxLjEwLjIzMDUuMQkxMDAJNQkyMgnZhdix24zZhSDZhdmI2LPZiNuMCdmH2YUJSVI1MzAyMjAxNzAwMDEwMTAwMDA0NjQwMDEJMTM5OS8xMC8xMAkxMQ0KMS4xMC4yMzA1LjEJMTAwCTMJMjIJ2YXYsduM2YUg2YXZiNiz2YjbjAnZh9mFCUlSNTMwMjIwMTcwMDAxMDEwMDAwNDY0MDAxCTEzOTkvMTAvMDgJMTE=',
  'FileUniqueIdentifier':'ACH9910081000016',
  'TransactionId':'C5163-E1ee30fa5a2c24cadb872722'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_InvalidaData_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
 'FileContent':'QUNIOTkxMDA4MTAwMDAxNg0KMS4xMC4yMzA1LjEJMTAwCTcJMDEwCdi52YTbjCDYp9it2YXYr9uMCdmH2YUJSVI2MzAxMDAwMDQwMDEwMDA5MDEwMTEwMDgJMTM5OS8xMC8xMAkxDQoxLjEwLjIzMDUuMQkxMDAJNQkyMgnZhdix24zZhSDZhdmI2LPZiNuMCdmH2YUJSVI1MzAyMjAxNzAwMDEwMTAwMDA0NjQwMDEJMTM5OS8xMC8xMAkxMQ0KMS4xMC4yMzA1LjEJMTAwCTMJMjIJ2YXYsduM2YUg2YXZiNiz2YjbjAnZh9mFCUlSNTMwMjIwMTcwMDAxMDEwMDAwNDY0MDAxCTEzOTkvMTAvMDgJMTE=',
  'FileUniqueIdentifier':'ACH991081000016',
  'TransactionId':'C5163-E1ee30fa5a2c24cadb877815cbe4aa599-2722'
    }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
  <rsCode>ACH_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>
ردیف 3: تاریخ تراکنش باید از تاریخ جاری به بعد باشد
</errorMessage>
  <responseTimeMillis>3464</responseTimeMillis>
  <requestDateTime>1399/10/10-08:41.35.503</requestDateTime>
  <responseDateTime>1399/10/10-08:41.38.967</responseDateTime>
</com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
