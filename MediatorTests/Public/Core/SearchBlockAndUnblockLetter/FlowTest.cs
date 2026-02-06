using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchBlockAndUnblockLetter
{
    public class FlowTest : MediatorInitializer<Mediator.Core.SearchBlockAndUnblockLetter.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidDepositNumber_RsCode1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""depositNumber"": ""1.10.21.73""}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.BlockLetterReturnVO>
  <blockLetters>
    <com.fanap.business.deposit.service.valueobjects.BlockLetterVO>
      <operationName>انسداد واریز </operationName>
      <letterIdentifier>18673718298</letterIdentifier>
      <receiptDate>1399/01/31</receiptDate>
      <title>مسدودي موجود? سرده</title>
      <number>18767</number>
      <date>1398/11/26</date>
      <deadline>1399/01/01</deadline>
      <causeCode>otherBlockCause</causeCode>
      <causeValue>ساير</causeValue>
      <blockOrUnblockPassword>c4ca4238a0b923820dcc509a6f75849b</blockOrUnblockPassword>
      <relatedLetterNumber>1</relatedLetterNumber>
      <swiftCode>IRR</swiftCode>
      <amount></amount>
    </com.fanap.business.deposit.service.valueobjects.BlockLetterVO>
    <com.fanap.business.deposit.service.valueobjects.BlockLetterVO>
      <operationName>رفع انسداد موجودی </operationName>
      <letterIdentifier>18898409630</letterIdentifier>
      <receiptDate>1400/02/19</receiptDate>
      <title>sssss</title>
      <context>Organization  1</context>
      <number>12345678356</number>
      <date>1400/02/19</date>
      <deadline>1400/02/20</deadline>
      <causeCode>judicialOrder</causeCode>
      <causeValue>دستور مقام قضایی</causeValue>
      <blockOrUnblockPassword>c4ca4238a0b923820dcc509a6f75849b</blockOrUnblockPassword>
      <swiftCode>IRR</swiftCode>
      <amount>1000</amount>
    </com.fanap.business.deposit.service.valueobjects.BlockLetterVO>
  </blockLetters>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>14103</responseTimeMillis>
  <requestDateTime>1400/02/19-11:13.46.170</requestDateTime>
  <responseDateTime>1400/02/19-11:14.00.273</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.BlockLetterReturnVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode:1", DispatcherMessage.EndPointResponse.Replace("\"", ""));
        }

        [Fact]
        public async Task Mediator_InvalidDepositNumber_RsCode1079()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""depositNumber"": ""1.10.21""}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.BlockLetterReturnVO>
  <rsCode>DE_06</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>شماره سپرده نامعتبر است.</errorMessage>
  <responseTimeMillis>31731</responseTimeMillis>
  <requestDateTime>1400/02/19-15:21.11.629</requestDateTime>
  <responseDateTime>1400/02/19-15:21.43.360</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.BlockLetterReturnVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode:1079", DispatcherMessage.EndPointResponse.Replace("\"", ""));
        }

        [Fact]
        public async Task Mediator_DepositNumberIsEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""depositNumber"": """"}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
