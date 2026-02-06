using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchCheque
{
    public class FlowTest : MediatorInitializer<Mediator.Core.SearchCheque.Mediator>
    {
        [Fact]
        public async Task Mediator_validData_success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""ChequeBookId"":"""",
	                    ""FromChequeDepositDate"":"""",
	                    ""ToChequeDepositDate"":"""",
	                    ""FromChequeDate"":"""",
	                    ""ToChequeDate"":"""",
	                    ""IssuerBankId"":-1,
	                    ""MinChequeAmount"":"""",
	                    ""MaxChequeAmount"":"""",
	                    ""ChequeNumber"":""0/124160"",
	                    ""FirstResult"":0,
	                    ""MaxResult"":100,
	                    ""CommittedDepositNumber"":"""",
	                    ""PayeeDepositNumber"":"""",
	                    ""ChequeStateId"":"""",
	                    ""CurrencyId"":"""",}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list>
                                  <com.fanap.business.deposit.valueobjects.cheque.ChequeSearchReturnVO>
                                    <type>عادی</type>
                                    <chequeNumber>0/124160</chequeNumber>
                                    <chequeAmount>0</chequeAmount>
                                    <settlementAmount></settlementAmount>
                                    <chequeDate></chequeDate>
                                    <state>قابل استفاده</state>
                                    <ownerBankCode>57</ownerBankCode>
                                    <ownerBankName>پاسارگاد</ownerBankName>
                                    <ownerBranchCode>1</ownerBranchCode>
                                    <ownerBranchName>ستاد</ownerBranchName>
                                    <acquireBankName>پاسارگاد</acquireBankName>
                                    <acquireBankCode>57</acquireBankCode>
                                    <settlementDate></settlementDate>
                                    <chequeDepositDate></chequeDepositDate>
                                    <committedDepositNumber>1.50.10010.2</committedDepositNumber>
                                    <committedDepositTitle>سپرده حقيقي قرض الحسنه ارزي- ارزی فاطمه حيدري</committedDepositTitle>
                                    <payeeDepositNumber></payeeDepositNumber>
                                    <payeeDepositTitle></payeeDepositTitle>
                                    <printedDate></printedDate>
                                    <printedAmount></printedAmount>
                                    <transferMoneyBillNumber></transferMoneyBillNumber>
                                    <rsCode>DE_01</rsCode>
                                    <transactionCode>-1</transactionCode>
                                    <otherValues/>
                                    <errorMessage></errorMessage>
                                    <responseTimeMillis>2870</responseTimeMillis>
                                    <requestDateTime>1399/08/15-12:15.27.761</requestDateTime>
                                    <responseDateTime>1399/08/15-12:15.30.631</responseDateTime>
                                  </com.fanap.business.deposit.valueobjects.cheque.ChequeSearchReturnVO>
                                </list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
        }
        [Fact]
        public async Task Mediator_InvalidData_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""ChequeBookId"":"""",
	                    ""FromChequeDepositDate"":"""",
	                    ""ToChequeDepositDate"":"""",
	                    ""FromChequeDate"":"""",
	                    ""ToChequeDate"":"""",
	                    ""IssuerBankId"":,
	                    ""MinChequeAmount"":"""",
	                    ""MaxChequeAmount"":"""",
	                    ""ChequeNumber"":""0/124160"",
	                    ""FirstResult"":0,
	                    ""MaxResult"":100,
	                    ""CommittedDepositNumber"":"""",
	                    ""PayeeDepositNumber"":"""",
	                    ""ChequeStateId"":"""",
	                    ""CurrencyId"":"""",}");
          await  Assert.ThrowsAsync<MediatorException>(async() => {
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
          });
        }

        [Fact]
        public async Task Mediator_IsBadRequest_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""ChequeBookId"":"""",
	                    ""FromChequeDepositDate"":"""",
	                    ""ToChequeDepositDate"":"""",
	                    ""FromChequeDate"":"""",
	                    ""ToChequeDate"":"""",
	                    ""IssuerBankId"":-1,
	                    ""MinChequeAmount"":"""",
	                    ""MaxChequeAmount"":"""",
	                    ""ChequeNumber"":""0/124160"",
	                    ""FirstResult"":0,
	                    ""MaxResult"":100,
	                    ""CommittedDepositNumber"":"""",
	                    ""PayeeDepositNumber"":"""",
	                    ""ChequeStateId"":""تست"",
	                    ""CurrencyId"":"""",}");
            await Assert.ThrowsAsync<MediatorException>(async () => {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }


        [Fact]
        public async Task Mediator_InvalidaData_GeneralVO()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""ChequeBookId"":"""",
	                    ""FromChequeDepositDate"":""0812"",
	                    ""ToChequeDepositDate"":"""",
	                    ""FromChequeDate"":"""",
	                    ""ToChequeDate"":"""",
	                    ""IssuerBankId"":1,
	                    ""MinChequeAmount"":"""",
	                    ""MaxChequeAmount"":"""",
	                    ""ChequeNumber"":""0/124160"",
	                    ""FirstResult"":0,
	                    ""MaxResult"":100,
	                    ""CommittedDepositNumber"":"""",
	                    ""PayeeDepositNumber"":"""",
	                    ""ChequeStateId"":"""",
	                    ""CurrencyId"":"""",}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>EXCEPTION</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage>فرمت تاریخ ورودی ( 1 ) نامعتبر است.</errorMessage>
                      <responseTimeMillis>26457</responseTimeMillis>
                      <requestDateTime>1399/08/15-12:24.32.572</requestDateTime>
                      <responseDateTime>1399/08/15-12:24.59.029</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("فرمت تاریخ ورودی", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 

        }

        [Fact]
        public async Task Mediator_ValidData_SuccessWithOldOwnerIban()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""ChequeBookId"":"""",
	                    ""FromChequeDepositDate"":"""",
	                    ""ToChequeDepositDate"":"""",
	                    ""FromChequeDate"":"""",
	                    ""ToChequeDate"":"""",
	                    ""IssuerBankId"":-1,
	                    ""MinChequeAmount"":"""",
	                    ""MaxChequeAmount"":"""",
	                    ""ChequeNumber"":""0/124160"",
	                    ""FirstResult"":0,
	                    ""MaxResult"":100,
	                    ""CommittedDepositNumber"":"""",
	                    ""PayeeDepositNumber"":"""",
	                    ""ChequeStateId"":"""",
	                    ""CurrencyId"":"""",}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list>
  <com.fanap.business.deposit.valueobjects.cheque.ChequeSearchReturnVO>
    <type>عادی</type>
    <chequeNumber>1/0274571</chequeNumber>
    <chequeAmount>1</chequeAmount>
    <settlementAmount></settlementAmount>
    <chequeDate>1399/11/12</chequeDate>
    <state>برگشتي</state>
    <ownerBankCode>57</ownerBankCode>
    <ownerBankName>پاسارگاد</ownerBankName>
    <ownerBranchCode>201</ownerBranchCode>
    <ownerBranchName>آفريقا</ownerBranchName>
    <acquireBankName>پاسارگاد</acquireBankName>
    <acquireBankCode>57</acquireBankCode>
    <settlementDate>1399/11/12</settlementDate>
    <chequeDepositDate></chequeDepositDate>
    <committedDepositNumber>201.20.101115.1</committedDepositNumber>
    <committedDepositTitle>سپرده حقيقي پس انداز جاري- ريالي MUHAMMAD TANVEER</committedDepositTitle>
    <payeeDepositNumber></payeeDepositNumber>
    <payeeDepositTitle></payeeDepositTitle>
    <printedDate></printedDate>
    <printedAmount></printedAmount>
    <transferMoneyBillNumber></transferMoneyBillNumber>
    <isBlocked>false</isBlocked>
    <isResolvedNegative>true</isResolvedNegative>
    <sayadSerialNumber>5373990000274571</sayadSerialNumber>
    <oldOwnerIban>IR030570020102000101115519</oldOwnerIban>
    <rsCode>DE_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>23915</responseTimeMillis>
    <requestDateTime>1400/05/23-13:17.16.037</requestDateTime>
    <responseDateTime>1400/05/23-13:17.39.952</responseDateTime>
  </com.fanap.business.deposit.valueobjects.cheque.ChequeSearchReturnVO>
</list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var depositNumberOrIBAN = DispatcherMessage.GetExtraValue<string>("DepositNumberOrIBAN");
            Assert.Equal("IR030570020102000101115519", depositNumberOrIBAN);
        }
    }
}
