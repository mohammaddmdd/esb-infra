using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Shaparak.ShaparakPayaTransferRequest
{
    public class FlowTest : MediatorInitializer<Mediator.Shaparak.PayaTransferRequest.Start.Mediator>
    {
        public Mediator.Shaparak.PayaTransferRequest.Start.Mediator  ShaparakStart=>
            (Mediator.Shaparak.PayaTransferRequest.Start.Mediator)Activator.CreateInstance(typeof(Mediator.Shaparak.PayaTransferRequest.Start.Mediator));
        public Mediator.TransferPayaRequest.Mediator PayaTransfer =>
           (Mediator.TransferPayaRequest.Mediator)Activator.CreateInstance(typeof(Mediator.TransferPayaRequest.Mediator));
        public Mediator.Shaparak.PayaTransferRequest.End.Mediator ShaparakEnd =>
           (Mediator.Shaparak.PayaTransferRequest.End.Mediator)Activator.CreateInstance(typeof(Mediator.Shaparak.PayaTransferRequest.End.Mediator));


        [Fact]
        public async Task PayaTransfer_WhenInputDataIsValid_ReturnNullErrorObject()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[{
                        'sourceIban': 'IR560570020104000010068001',
                        'transferType': 0,
                        'transactionDate': 1533168000000,
                        'trackingNumber': '69698985',
                        'referenceNumber': '',
                        'amount': 20,
                        'destinationIban': 'IR530220170001010000464001',
                        'ownerName' :'مالک سپرده تستی' ,
                        'ownerNationalId': '3860629824',
                        'description': 'شرح تراکنش'
         }]");
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.Transactions = new CustomList<ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction>();
            DispatcherMessage.ClientId = 5163;
            await PayaTransfer.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
          <cts>
            <com.fanap.business.ach.valueobjects.CTRequestReturnResult>
              <id>18709198406</id>
              <transferMoneyBillNumber></transferMoneyBillNumber>
              <endToEndId>139905060572705119</endToEndId>
              <registerDate>1399/05/06</registerDate>
              <address>محل سکونت - تهران - تهران - تهران - تهران -   پلاک 6</address>
              <customerNumber>10068</customerNumber>
              <postalCode>1364676661</postalCode>
              <destinationIBAN>IR530220170001010000464001</destinationIBAN>
              <emailAddress></emailAddress>
              <transferDescription>شرح تراکنش    شرح مبدا:     شرح مقصد:</transferDescription>
              <nationalCode>3860629824</nationalCode>
              <registrantBranchCode>100</registrantBranchCode>
              <dueDate>1399/05/06</dueDate>
              <amount>20</amount>
              <sourceDepositNumber>201.40.10068.1</sourceDepositNumber>
              <senderReturnDepositNumber>201.40.10068.1</senderReturnDepositNumber>
              <registerTime>15:00.47.738</registerTime>
              <receiverFullName>مالک سهرده تستی</receiverFullName>
              <fullName>ميترا فلاح زاده</fullName>
              <phoneNumber>09121434286، 09123265985</phoneNumber>
              <depositIBAN>IR560570020104000010068001</depositIBAN>
              <destinationBankCode>22</destinationBankCode>
              <destinationBankName>توسعه تعاون</destinationBankName>
              <state>ثبت شده</state>
              <rsCode>-1</rsCode>
              <transactionCode>-1</transactionCode>
              <otherValues/>
              <errorMessage></errorMessage>
              <responseTimeMillis>0</responseTimeMillis>
              <requestId></requestId>
            </com.fanap.business.ach.valueobjects.CTRequestReturnResult>
          </cts>
          <rsCode>ACH_01</rsCode>
          <transactionCode>0.0.0.0:8080$994_1595845845273_admin_10.20.11.112_100</transactionCode>
          <otherValues/>
          <errorMessage></errorMessage>
          <responseTimeMillis>37690</responseTimeMillis>
          <requestDateTime>1399/05/06-15:00.13.979</requestDateTime>
          <responseDateTime>1399/05/06-15:00.51.669</responseDateTime>
        </com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
        ";
            await PayaTransfer.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await ShaparakEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errors:null", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenInputDataIsInvalid_ReturnNullTransactionId()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[{
                        'sourceIban': 'IR560570020104000010068001',
                        'transferType': 0,
                        'transactionDate': 1533168000000,
                        'trackingNumber': '69698985',
                        'referenceNumber': '',
                        'amount': 20,
                        'destinationIban': 'IR530220170001015543464001',
                        'ownerName' :'مالک سپرده تستی' ,
                        'ownerNationalId': '3860629824',
                        'description': 'شرح تراکنش'
         }]");
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.Transactions = new CustomList<ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction>();
            DispatcherMessage.ClientId = 5163;
            await PayaTransfer.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
  <rsCode>ACH_99</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>کد کنترلی شماره شبا نامعتبر است
کد کنترلی شماره شبا نامعتبر است</errorMessage>
  <responseTimeMillis>1716</responseTimeMillis>
  <requestDateTime>1399/05/13-11:29.30.548</requestDateTime>
  <responseDateTime>1399/05/13-11:29.32.264</responseDateTime>
</com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
        ";
            await PayaTransfer.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await ShaparakEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"transactionId:null", response);
        }

        #region BadRequest
        [Fact]
        public async Task PayaTransfer_WhenJsonFormatIsInvalid_ReturnBadRequest()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[{
                'sourceIban': 'IR690570000102000010003001',
                ]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"IsSuccess:false", response);
            Assert.Contains(@"Invalid Json", response);
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
        }
        [Fact]
        public async Task PayaTransfer_WhenInputDataIsNull_ReturnBadRequest()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"IsSuccess:false", response);
            Assert.Contains(@"Sequence contains no elements", response);
        }

        [Fact]
        public async Task PayaTransfer_WhenInputDataCountIsZero_ReturnBadRequest()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"IsSuccess:false", response);
            Assert.Contains(@"input data is wrong", response);

        }

        [Fact]
        public async Task PayaTransfer_WhenTransferTypeIsOutOfRange_ReturnBadRequest()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[{
                'sourceIban': 'IR690570000102000010003001',
                'transferType': 8,
                'transactionDate': 1533168000000,
                'trackingNumber': '',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': '',
                'ownerName' :'' ,
                'ownerNationalId': '',
                'description': ''}]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"IsSuccess:false", response);
            Assert.Contains(@"Invalid TransferType", response);
        }

        [Fact]
        public async Task PayaTransfer_WhenAmountIsOutOfRange_ReturnBadRequest()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[{
                'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '',
                'referenceNumber': '',
                'amount': -4,
                'destinationIban': '',
                'ownerName' :'' ,
                'ownerNationalId': '',
                'description': ''
}]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"IsSuccess:false", response);
            Assert.Contains(@"Invalid Amount", response);

        }

        [Fact]
        public async Task PayaTransfer_WhenTransactionDateIsOutOfRange_ReturnBadRequest()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[{
                'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 'test',
                'trackingNumber': '1116041159810000401',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
                }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"IsSuccess:false", response);
        }

        [Fact]
        public async Task PayaTransfer_WhenInputCountExceedsTheLimitation_ReturnBadRequest()
        {
            //Arrange
            //The current maximum limitation is 2.
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"[{
                'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
 },
{
                'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '222',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
 },
{
                'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '333',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
 }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"IsSuccess:false", response);
            Assert.Contains(@"The number of transactions are more than maximum allowed", response);
        }
        #endregion BadRequest

        #region Mandatory
        [Fact]
        public async Task PayaTransfer_WhenSourceIbanIsNullOrEmpty_ReturnErrorCode1()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
                'sourceIban': '',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:1", response);
            Assert.Contains(@"extraData:SourceIban", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenTransferTypeIsNullOrEmpty_ReturnErrorCode1()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
                'sourceIban': 'IR690570000102000010003001',
                'transferType': null,
                'transactionDate': 1533168000000,
                'trackingNumber': '111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"Invalid data type : transferType", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenTrackingNumberIsNullOrEmpty_ReturnErrorCode1()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
                'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'trackingNumber': '',
                'transactionDate': 1533168000000,
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:1", response);
            Assert.Contains(@"extraData:TrackingNumber", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenAmountIsNullOrEmpty_ReturnErrorCode1()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '111',
                'referenceNumber': '',
                'amount': null,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest);
            Assert.Contains(@"Invalid data type : amount", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenDestinationIbanIsEmpty_ReturnErrorCode1()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': '',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:1", response);
            Assert.Contains(@"extraData:DestinationIban", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenOwnerNameIsNullOrEmpty_ReturnErrorCode1()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:1", response);
            Assert.Contains(@"extraData:OwnerName", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenOwnerNationalIdIsNullOrEmpty_ReturnErrorCode1()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'' ,
                'ownerNationalId': '',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:1", response);
            Assert.Contains(@"extraData:OwnerNationalId", response);
        }
        #endregion Mandatory

        #region ValidateRange

        [Fact]
        public async Task PayaTransfer_WhenLengthOfTrackingNumberIsGreaterThan64_ReturnErrorCode5()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '11132436383453948583475387458374587349857398745938745937458734957839475345',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:5", response);
            Assert.Contains(@"extraData:TrackingNumber", response);
            Assert.Contains(@"errorDescription:input data is wrong", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenLengthOfSourceIbanIsNot26_ReturnErrorCode5()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR6905700001020000',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '111111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:5", response);
            Assert.Contains(@"extraData:SourceIban", response);
            Assert.Contains(@"errorDescription:input data is wrong", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenSourceIbanIsNotStartWithIR_ReturnErrorCode5()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': '690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '111111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:5", response);
            Assert.Contains(@"extraData:SourceIban", response);
            Assert.Contains(@"errorDescription:input data is wrong", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenLengthOfDestinationIbanIsNot26_ReturnErrorCode5()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '111111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:5", response);
            Assert.Contains(@"extraData:DestinationIban", response);
            Assert.Contains(@"errorDescription:input data is wrong", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenDestinationIbanIsNotStartWithIR_ReturnErrorCode5()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '11111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': '530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:5", response);
            Assert.Contains(@"extraData:DestinationIban", response);
            Assert.Contains(@"errorDescription:input data is wrong", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenReferenceNumberIsNotNullAndItsLengthIsNot35_ReturnErrorCode5()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '11111',
                'referenceNumber': '11',
                'amount': 20,
                'destinationIban': '530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:5", response);
            Assert.Contains(@"extraData:ReferenceNumber", response);
            Assert.Contains(@"errorDescription:input data is wrong", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenLengthOfOwnerNameIsGreaterThan64_ReturnErrorCode5()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '1111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'jsdhfjsdfjsdfshdfhsdhfhsdfhsdfhsdhfhsdhfshdfhsdfsdfgdsfgdsfgdgfsdgdsfgdsgdsgdsg' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:5", response);
            Assert.Contains(@"extraData:OwnerName", response);
            Assert.Contains(@"errorDescription:input data is wrong", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenLengthOfOwnerNationalIdIsGreaterThan64_ReturnErrorCode5()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '1111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'jsdhfjsdfjsdfshdfhsdhfhsdfhsdfhsdhfhsdhfshdfhsdfsdfgdsfgdsfgdgfsdgdsfgdsgdsgdsg' ,
                'ownerNationalId': '12',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:5", response);
            Assert.Contains(@"extraData:OwnerNationalId", response);
            Assert.Contains(@"errorDescription:input data is wrong", response);
        }
        [Fact]
        public async Task PayaTransfer_WhentransferTypeIsNotPaya_ReturnErrorCode6()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690570000102000010003001',
                'transferType': 1,
                'transactionDate': 1533168000000,
                'trackingNumber': '1111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:6", response);
            Assert.Contains(@"extraData:TransferType", response);
            Assert.Contains(@"errorDescription:The requested transaction hasn't been implemented", response);
        }
        #endregion
        #region ValidateIban
        [Fact]
        public async Task PayaTransfer_WhenBankIdIsNotPasargad_ReturnErrorCode5()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690210000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530220170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:5", response);
            Assert.Contains(@"extraData:SourceIban", response);
            Assert.Contains(@"errorDescription:The entered SourceIban does not belong to the source bank", response);
        }
        [Fact]
        public async Task PayaTransfer_WhenSourceAndDestinationBankIdAreSame_ReturnErrorCode5()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
               [{
             'sourceIban': 'IR690570000102000010003001',
                'transferType': 0,
                'transactionDate': 1533168000000,
                'trackingNumber': '111',
                'referenceNumber': '',
                'amount': 20,
                'destinationIban': 'IR530570170001010000464001',
                'ownerName' :'تست' ,
                'ownerNationalId': '3860629824',
                'description': 'شرح تراکنش'
               }]");

            //Act
            await ShaparakStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            Assert.True(DispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"errorCode:5", response);
            Assert.Contains(@"extraData:DestinationIban", response);
            Assert.Contains(@"errorDescription:It is not possible to transfer from the source bank to the same destination bank", response);
        }
        #endregion 
    }
}

