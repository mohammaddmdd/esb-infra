using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.TransferSatnaRequestB2C
{
    public class FlowTest : MediatorInitializer<Mediator.Core.TransferSatnaRequestB2C.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""TransactionId"":"""",""Amount"":""10"",""Description"":""شرح جهت ثبت b2c"", ""SourceAccount"":""1-1-*010102124-IRR-1"",""RecieverNameOrCompanyType"":""الهام"",""RecieverFamilyNameOrCompanyName"":""خدابنده لو"", ""DestinationIban"":""IR530220170001010000464001"",""DestBankCode"":""22""}"},
            new object[] { @"{""TransactionId"":""C5163-Eb04f0d7a3fdc4e4ea3a248145874f015-20210512151151555-3431"",""Amount"":"""",""Description"":""شرح جهت ثبت b2c"", ""SourceAccount"":""1-1-*010102124-IRR-1"",""RecieverNameOrCompanyType"":""الهام"",""RecieverFamilyNameOrCompanyName"":""خدابنده لو"", ""DestinationIban"":""IR530220170001010000464001"",""DestBankCode"":""22""}"},
            new object[] { @"{""TransactionId"":""C5163-Eb04f0d7a3fdc4e4ea3a248145874f015-20210512151151555-3431"",""Amount"":""10"",""Description"":"""", ""SourceAccount"":""1-1-*010102124-IRR-1"",""RecieverNameOrCompanyType"":""الهام"",""RecieverFamilyNameOrCompanyName"":""خدابنده لو"", ""DestinationIban"":""IR530220170001010000464001"",""DestBankCode"":""22""}"},
            new object[] { @"{""TransactionId"":""C5163-Eb04f0d7a3fdc4e4ea3a248145874f015-20210512151151555-3431"",""Amount"":""10"",""Description"":""شرح جهت ثبت b2c"", ""SourceAccount"":"""",""RecieverNameOrCompanyType"":""الهام"",""RecieverFamilyNameOrCompanyName"":""خدابنده لو"", ""DestinationIban"":""IR530220170001010000464001"",""DestBankCode"":""22""}"},
            new object[] { @"{""TransactionId"":""C5163-Eb04f0d7a3fdc4e4ea3a248145874f015-20210512151151555-3431"",""Amount"":""10"",""Description"":""شرح جهت ثبت b2c"", ""SourceAccount"":""1-1-*010102124-IRR-1"",""RecieverNameOrCompanyType"":"""",""RecieverFamilyNameOrCompanyName"":""خدابنده لو"", ""DestinationIban"":""IR530220170001010000464001"",""DestBankCode"":""22""}"},
            new object[] { @"{""TransactionId"":""C5163-Eb04f0d7a3fdc4e4ea3a248145874f015-20210512151151555-3431"",""Amount"":""10"",""Description"":""شرح جهت ثبت b2c"", ""SourceAccount"":""1-1-*010102124-IRR-1"",""RecieverNameOrCompanyType"":""الهام"",""RecieverFamilyNameOrCompanyName"":"""", ""DestinationIban"":""IR530220170001010000464001"",""DestBankCode"":""22""}"},
            new object[] { @"{""TransactionId"":""C5163-Eb04f0d7a3fdc4e4ea3a248145874f015-20210512151151555-3431"",""Amount"":""10"",""Description"":""شرح جهت ثبت b2c"", ""SourceAccount"":""1-1-*010102124-IRR-1"",""RecieverNameOrCompanyType"":""الهام"",""RecieverFamilyNameOrCompanyName"":""خدابنده لو"", ""DestinationIban"":"""",""DestBankCode"":""22""}"},
            new object[] { @"{""TransactionId"":""C5163-Eb04f0d7a3fdc4e4ea3a248145874f015-20210512151151555-3431"",""Amount"":""10"",""Description"":""شرح جهت ثبت b2c"", ""SourceAccount"":""1-1-*010102124-IRR-1"",""RecieverNameOrCompanyType"":""الهام"",""RecieverFamilyNameOrCompanyName"":""خدابنده لو"", ""DestinationIban"":""IR530220170001010000464001"",""DestBankCode"":""""}"},

        };
        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_WithEmptyData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
        [Fact]
        public async Task Mediator_WithInvalidData_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-Eb04f0d7a3fdc4e4ea3a248145874f015-20210512151151555-3431"",""Amount"":""10"",""Description"":""شرح جهت ثبت b2c"", ""SourceAccount"":""**1"",""RecieverNameOrCompanyType"":""الهام"",""RecieverFamilyNameOrCompanyName"":""خدابنده لو"", ""DestinationIban"":""IR530220170001010000464001"",""DestBankCode"":""22""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                      <rsCode>SATNA_113</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>شماره حساب انتخابی نامعتبر می باشد 1-1-2505-IRR</errorMessage>
                                                      <responseTimeMillis>109</responseTimeMillis>
                                                      <requestDateTime>1400/02/18-10:08.19.214</requestDateTime>
                                                      <responseDateTime>1400/02/18-10:08.19.323</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-Eb04f0d7a3fdc4e4ea3a248145874f015-20210512151151555-3431"",""Amount"":""10"",""Description"":""شرح جهت ثبت b2c"", ""SourceAccount"":""1-1-*010102124-IRR-1"",""RecieverNameOrCompanyType"":""الهام"",""RecieverFamilyNameOrCompanyName"":""خدابنده لو"", ""DestinationIban"":""IR530220170001010000464001"",""DestBankCode"":""22""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.satna.valueobjects.RegisterB2CMessageServiceVO>
                                                    <cost>1000</cost>
                                                    <creationDate>1400/02/18</creationDate>
                                                    <userReferenceNumber>140002180701000002</userReferenceNumber>
                                                    <creationTime>09:58:35</creationTime>
                                                    <currencyId>1087</currencyId>
                                                    <currency>ريال</currency>
                                                    <destinationBankCode>22</destinationBankCode>
                                                    <destinationBank>توسعه تعاون</destinationBank>
                                                    <detail>شرح جهت ثبت b2c</detail>
                                                    <referenceNumber>0002180701000002</referenceNumber>
                                                    <sourceBankCode>70</sourceBankCode>
                                                    <sourceBank>قرض الحسنه رسالت</sourceBank>
                                                    <status>آماده ارسال به بانک مرکزی</status>
                                                    <recieverPhoneNumber>88226633</recieverPhoneNumber>
                                                    <recieverPostalCode>1234567891</recieverPostalCode>
                                                    <recieverNationalCode>0015698487</recieverNationalCode>
                                                    <detailType>امور بیمه خدمات</detailType>
                                                    <transactionChannel>TELLER</transactionChannel>
                                                    <moneySourceAccount>1-1-*010102124-IRR-1</moneySourceAccount>
                                                    <instructionId>123</instructionId>
                                                    <recieverFamilyNameOrCompanyName>خدابنده لو</recieverFamilyNameOrCompanyName>
                                                    <recieverNameOrCompanyType>الهام</recieverNameOrCompanyType>
                                                    <destinationIban>IR530220170001010000464001</destinationIban>
                                                    <rsCode>SATNA_01</rsCode>
                                                    <transactionCode>-1</transactionCode>
                                                    <otherValues/>
                                                    <errorMessage></errorMessage>
                                                    <responseTimeMillis>6287</responseTimeMillis>
                                                    <requestDateTime>1400/02/18-09:58.29.255</requestDateTime>
                                                    <responseDateTime>1400/02/18-09:58.35.542</responseDateTime>
                                                   </com.fanap.business.satna.valueobjects.RegisterB2CMessageServiceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
