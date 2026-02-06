using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetDepositSmsInfo
{
    public class MediatorTests : MediatorInitializer<global::Mediator.Core.GetDepositSmsInfo.Mediator>
    {
        [Fact]
        public async Task Mediator_HasActiveSms_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumberOrIban"":""201.20.10010.1""}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.DepositLightSmsInfoVO>
                                      <sendSmsForDebtor>true</sendSmsForDebtor>
                                      <sendSmsForCreditor>true</sendSmsForCreditor>
                                      <smsCreditorAmountFrom>5</smsCreditorAmountFrom>
                                      <smsCreditorAmountTo>0</smsCreditorAmountTo>
                                      <smsDebtorAmountFrom>10</smsDebtorAmountFrom>
                                      <smsDebtorAmountTo>0</smsDebtorAmountTo>
                                      <rsCode>DE_01</rsCode>
                                      <transactionCode>-1</transactionCode>
                                      <otherValues/>
                                      <errorMessage></errorMessage>
                                      <responseTimeMillis>6427</responseTimeMillis>
                                      <requestDateTime>1399/04/22-17:31.38.951</requestDateTime>
                                      <responseDateTime>1399/04/22-17:31.45.378</responseDateTime>
                                    </com.fanap.business.deposit.valueobjects.DepositLightSmsInfoVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_InActiveSms_Unsuccessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumberOrIban"":""202.20.10010.1""}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                  <rsCode>EXCEPTION</rsCode>
                                                  <transactionCode>-1</transactionCode>
                                                  <otherValues/>
                                                  <errorMessage>سپرده یافت نشد</errorMessage>
                                                  <responseTimeMillis>765</responseTimeMillis>
                                                  <requestDateTime>1399/04/23-09:26.25.275</requestDateTime>
                                                  <responseDateTime>1399/04/23-09:26.26.040</responseDateTime>
                                                </com.fanap.business.deposit.valueobjects.GeneralVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

    }
}
