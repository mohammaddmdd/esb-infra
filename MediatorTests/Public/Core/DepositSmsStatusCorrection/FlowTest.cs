using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.DepositSmsStatusCorrection
{
    public class FlowTest : MediatorInitializer<Mediator.Core.DepositSmsStatusCorrection.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Succeess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                ""DepositNumber"":""1.10.1357.1"",
	                                ""SendSmsForCreditor"":""true"",
	                                ""SendSmsForDebtor"":""true"",
	                                ""SmsCreditorAmountFrom"":""1000000"",
	                                ""SmsCreditorAmountTo"":""1000000"",
	                                ""SmsDebtorAmountFrom"":""1000000"",
	                                ""SmsDebtorAmountTo"":""1000000"",
                                }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.CheckDepositSmsInfoChangeVO>
                                  <isDepositSmsCreditorAmountFromChanged>true</isDepositSmsCreditorAmountFromChanged>
                                  <rsCode>DE_01</rsCode>
                                  <transactionCode>-1</transactionCode>
                                  <otherValues/>
                                  <errorMessage></errorMessage>
                                  <responseTimeMillis>14196</responseTimeMillis>
                                  <requestDateTime>1399/04/31-15:32.39.615</requestDateTime>
                                  <responseDateTime>1399/04/31-15:32.53.811</responseDateTime>
                                </com.fanap.business.deposit.valueobjects.CheckDepositSmsInfoChangeVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_InvalidData_Unsucceess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                ""DepositNumber"":""1.10.1357.12"",
	                                ""SendSmsForCreditor"":""true"",
	                                ""SendSmsForDebtor"":""true"",
	                                ""SmsCreditorAmountFrom"":""1000000"",
	                                ""SmsCreditorAmountTo"":""1000000"",
	                                ""SmsDebtorAmountFrom"":""1000000"",
	                                ""SmsDebtorAmountTo"":""1000000"",}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.CheckDepositSmsInfoChangeVO>
                                  <rsCode>DE_06</rsCode>
                                  <transactionCode>-1</transactionCode>
                                  <otherValues/>
                                  <errorMessage>سپرده ای با شماره 1.10.1357.3451 وجود ندارد.</errorMessage>
                                  <responseTimeMillis>515</responseTimeMillis>
                                  <requestDateTime>1399/04/31-17:36.00.342</requestDateTime>
                                  <responseDateTime>1399/04/31-17:36.00.857</responseDateTime>
                                </com.fanap.business.deposit.valueobjects.CheckDepositSmsInfoChangeVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1079", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("false", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_EmptyValues_Succeess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                ""DepositNumber"":""1.10.1357.1"",
	                                ""SendSmsForCreditor"":"""",
	                                ""SendSmsForDebtor"":"""",
	                                ""SmsCreditorAmountFrom"":"""",
	                                ""SmsCreditorAmountTo"":"""",
	                                ""SmsDebtorAmountFrom"":"""",
	                                ""SmsDebtorAmountTo"":"""",
                                }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.CheckDepositSmsInfoChangeVO>
                                  <isDepositSmsCreditorAmountFromChanged>true</isDepositSmsCreditorAmountFromChanged>
                                  <rsCode>DE_01</rsCode>
                                  <transactionCode>-1</transactionCode>
                                  <otherValues/>
                                  <errorMessage></errorMessage>
                                  <responseTimeMillis>14196</responseTimeMillis>
                                  <requestDateTime>1399/04/31-15:32.39.615</requestDateTime>
                                  <responseDateTime>1399/04/31-15:32.53.811</responseDateTime>
                                </com.fanap.business.deposit.valueobjects.CheckDepositSmsInfoChangeVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
    }
}
