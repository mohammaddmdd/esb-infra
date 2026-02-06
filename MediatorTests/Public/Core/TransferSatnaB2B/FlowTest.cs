using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.TransferSatnaB2B
{
    public class FlowTest : MediatorInitializer<Mediator.TransferSatnaB2B.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""TransactionId"":"""",""Amount"":"""",""MoneySourceAccount"":"""", ""DestBankCode"":"""",""MessageCode"":"""",""Detail"":"""", ""CodeDetail"":""""}"},
            new object[] { @"{""TransactionId"":"""",""Amount"":""1000"",""MoneySourceAccount"":""1-1-*010102124-IRR-1"", ""DestBankCode"":""22"",""MessageCode"":""PPPU"",""Detail"":""واريز به حساب  بنام بانک پاسارگاد"", ""CodeDetail"":""واریز بحساب ""}"},
            new object[] { @"{""TransactionId"":""C5163-E2d95cd2bf90e4391be07f260dd0cc608-2627"",""Amount"":"""",""MoneySourceAccount"":""1-1-*010102124-IRR-1"", ""DestBankCode"":""22"",""MessageCode"":""PPPU"",""Detail"":""واريز به حساب  بنام بانک پاسارگاد"", ""CodeDetail"":""واریز بحساب ""}"},
            new object[] { @"{""TransactionId"":""C5163-E2d95cd2bf90e4391be07f260dd0cc608-2627"",""Amount"":""1000"",""MoneySourceAccount"":"""", ""DestBankCode"":""22"",""MessageCode"":""PPPU"",""Detail"":""واريز به حساب  بنام بانک پاسارگاد"", ""CodeDetail"":""واریز بحساب ""}"},
            new object[] { @"{""TransactionId"":""C5163-E2d95cd2bf90e4391be07f260dd0cc608-2627"",""Amount"":""1000"",""MoneySourceAccount"":""1-1-*010102124-IRR-1"", ""DestBankCode"":"""",""MessageCode"":""PPPU"",""Detail"":""واريز به حساب  بنام بانک پاسارگاد"", ""CodeDetail"":""واریز بحساب ""}"},
            new object[] { @"{""TransactionId"":""C5163-E2d95cd2bf90e4391be07f260dd0cc608-2627"",""Amount"":""1000"",""MoneySourceAccount"":""1-1-*010102124-IRR-1"", ""DestBankCode"":""22"",""MessageCode"":"""",""Detail"":""واريز به حساب  بنام بانک پاسارگاد"", ""CodeDetail"":""واریز بحساب ""}"},
            new object[] { @"{""TransactionId"":""C5163-E2d95cd2bf90e4391be07f260dd0cc608-2627"",""Amount"":""1000"",""MoneySourceAccount"":""1-1-*010102124-IRR-1"", ""DestBankCode"":""22"",""MessageCode"":""PPPU"",""Detail"":"""", ""CodeDetail"":""واریز بحساب ""}"},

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
        public async Task Mediator_WithInvalidSourceAccount_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E2d95cd2bf90e4391be07f260dd0cc608-2627"",""Amount"":""1000"",""MoneySourceAccount"":""1"", ""DestBankCode"":""22"",""MessageCode"":""PPPU"",""Detail"":""واريز به حساب  بنام بانک پاسارگاد"", ""CodeDetail"":""واریز بحساب ""}");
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
            Assert.Contains("شماره حساب انتخابی نامعتبر می باشد", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_WhenMessageCodeIsWrong_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E2d95cd2bf90e4391be07f260dd0cc608-2627"",""Amount"":""1000"",""MoneySourceAccount"":""1-1-*010102124-IRR-1"", ""DestBankCode"":""22"",""MessageCode"":""P"",""Detail"":""واريز به حساب  بنام بانک پاسارگاد"", ""CodeDetail"":""واریز بحساب ""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>SATNA_111</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>نام عملیات وارد شده نا معتبر است.</errorMessage>
  <responseTimeMillis>125</responseTimeMillis>
  <requestDateTime>1400/04/14-10:07.53.319</requestDateTime>
  <responseDateTime>1400/04/14-10:07.53.444</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("نام عملیات وارد شده نا معتبر است", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_WhenDestBankCodeIsWrong_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E2d95cd2bf90e4391be07f260dd0cc608-2627"",""Amount"":""1000"",""MoneySourceAccount"":""1-1-*010102124-IRR-1"", ""DestBankCode"":""0"",""MessageCode"":""PPPU"",""Detail"":""واريز به حساب  بنام بانک پاسارگاد"", ""CodeDetail"":""واریز بحساب ""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.satna.valueobjects.RegisterB2BMessageServiceVO>
  <rsCode>SATNA_10</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>بانک مقصد در لیست بانک های عضو ساتنا نمی باشد</errorMessage>
  <responseTimeMillis>4461</responseTimeMillis>
  <requestDateTime>1400/04/14-10:10.03.081</requestDateTime>
  <responseDateTime>1400/04/14-10:10.07.542</responseDateTime>
</com.fanap.business.satna.valueobjects.RegisterB2BMessageServiceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("بانک مقصد در لیست بانک های عضو ساتنا نمی باشد", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E2d95cd2bf90e4391be07f260dd0cc608-2627"",""Amount"":""1000"",""MoneySourceAccount"":""1-1-*010102124-IRR-1"", ""DestBankCode"":""22"",""MessageCode"":""PPPU"",""Detail"":""واريز به حساب  بنام بانک پاسارگاد"", ""CodeDetail"":""واریز بحساب ""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.satna.valueobjects.RegisterB2BMessageServiceVO>
  <cost>1000</cost>
  <creationDate>1400/04/14</creationDate>
  <creationTime>10:01:03</creationTime>
  <currencyId>1087</currencyId>
  <destBankCode>22</destBankCode>
  <detail>واريز به حساب  بنام بانک پاسارگاد</detail>
  <moneySourceAccount>1-1-*010102124-IRR-1</moneySourceAccount>
  <referenceNumber>0004140571000015</referenceNumber>
  <srcBankCode>57</srcBankCode>
  <messageCode>PPPU</messageCode>
  <messageTitle>خرید اوراق مشارکت</messageTitle>
  <transactionNumber>0.0.0.0:8080$41351_1625463062803_admin_10.20.11.112_117</transactionNumber>
  <status>آماده ارسال به بانک مرکزی</status>
  <codeDetail>واریز بحساب</codeDetail>
  <rsCode>SATNA_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>7691</responseTimeMillis>
  <requestDateTime>1400/04/14-10:00.55.564</requestDateTime>
  <responseDateTime>1400/04/14-10:01.03.255</responseDateTime>
</com.fanap.business.satna.valueobjects.RegisterB2BMessageServiceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
