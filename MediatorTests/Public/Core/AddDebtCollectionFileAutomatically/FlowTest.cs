using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Core.AddDebtCollectionFileAutomatically
{
    public class FlowTest : MediatorInitializer<Mediator.Core.AddDebtCollectionFileAutomatically.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""DcFileTypeCode"":"""",""LegalProcessingBranchCode"":"""",""CustomerNumber"":"""",""CurrencyCode"":"""",""CurrencyRateTableId"":"""",""CurrencyRateCode"":"""",""CurrencyRate"":,""LoanFile"":[{""LoanFileNumber"":"""",""LoanFileSanctionSerial"":""""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""""]}"},
            new object[] { @"{""DcFileTypeCode"":"""",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":49500,""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""""]}"},
            new object[] { @"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":"""",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":49500,""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""""]}"},
            new object[] { @"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":"""",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":49500,""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""""]}"},
            new object[] { @"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":"""",""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":49500,""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""""]}"},
            new object[] { @"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":"""",""CurrencyRate"":49500,""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""""]}"},
            new object[] { @"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":"""",""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""""]}"},
            new object[] { @"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":49500,""LoanFile"":[{""LoanFileNumber"":"""",""LoanFileSanctionSerial"":""""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""""]}"},
            new object[] { @"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":49500,""LoanFile""[{""LoanFileNumber"":"""",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""3600-119-10074-2"",""3600-119-10074-3""]}"},
            new object[] { @"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":49500,""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""3600-119-10074-2"",""3600-119-10074-3""]}"},
            new object[] { @"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":cc,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":49500,""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""3600-119-10074-2"",""3600-119-10074-3""]}"},
            new object[] { @"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":aa,""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""3600-119-10074-2"",""3600-119-10074-3""]}"},


        };
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":49500,""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""""]}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.service.debtcollection.serviceobjects.DCFileServiceDTO><dcFileNumber>1-565-10074-2</dcFileNumber><rsCode>DC_00</rsCode><transactionCode>-1</transactionCode><otherValues/><errorMessage></errorMessage><responseTimeMillis>79576</responseTimeMillis><requestDateTime>1400/04/15-13:53.41.418</requestDateTime><responseDateTime>1400/04/15-13:55.00.994</responseDateTime></com.fanap.service.debtcollection.serviceobjects.DCFileServiceDTO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_WhenCustomerNumberIsInvalid_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""11111111111111111"",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":49500,""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""""]}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.service.debtcollection.serviceobjects.DCFileServiceDTO>
  <rsCode>DC_99</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>در زیر سیستم مشتریان خطا رخ داده است‫. : شماره مشتری معتبر نیست</errorMessage>
  <responseTimeMillis>2574</responseTimeMillis>
  <requestDateTime>1400/04/22-12:56.53.947</requestDateTime>
  <responseDateTime>1400/04/22-12:56.56.521</responseDateTime>
</com.fanap.service.debtcollection.serviceobjects.DCFileServiceDTO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("در زیر سیستم مشتریان خطا رخ داده است‫. : شماره مشتری معتبر نیست", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenCurrencyCodeIsInvalid_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DcFileTypeCode"":""565"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":""a"",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":49500,""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""""]}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.service.debtcollection.serviceobjects.DCFileServiceDTO>
  <rsCode>DC_99</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>ارز انتخابی در سیستم تعریف نشده است.‫</errorMessage>
  <responseTimeMillis>8003</responseTimeMillis>
  <requestDateTime>1400/04/22-12:58.30.121</requestDateTime>
  <responseDateTime>1400/04/22-12:58.38.124</responseDateTime>
</com.fanap.service.debtcollection.serviceobjects.DCFileServiceDTO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("ارز انتخابی در سیستم تعریف نشده است", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenDcFileTypeCodeIsInvalid_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DcFileTypeCode"":""a"",""LegalProcessingBranchCode"":""1"",""CustomerNumber"":""10074"",""CurrencyCode"":""EURM"",""CurrencyRateTableId"":18296795407,""CurrencyRateCode"":""DC_BUY_CURRENCY_RATE_TYPE"",""CurrencyRate"":49500,""LoanFile"":[{""LoanFileNumber"":""119-000-10074-6"",""LoanFileSanctionSerial"":""21025""}],""GuaranteeFileNumber"":[""""],""CreditCardFileNumber"":[""""],""LetterOfCreditFileNumber"":[""""]}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.service.debtcollection.serviceobjects.DCFileServiceDTO>
  <rsCode>DC_99</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>نوع مورد نظر در سیستم وصول مطالبات تعریف نشده است و یا فعال نمی‌باشد‫.</errorMessage>
  <responseTimeMillis>2698</responseTimeMillis>
  <requestDateTime>1400/04/22-12:49.14.262</requestDateTime>
  <responseDateTime>1400/04/22-12:49.16.960</responseDateTime>
</com.fanap.service.debtcollection.serviceobjects.DCFileServiceDTO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("نوع مورد نظر در سیستم وصول مطالبات تعریف نشده است و یا فعال نمی‌باشد", endpointResponse);
        }



        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

    }
}
