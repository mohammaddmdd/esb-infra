using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.LoadDepositByOldIban
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.LoadDepositByOldIban.Mediator>
    {
        public static IEnumerable<object[]> invalidData = new List<object[]>()
        {
            new object[] {@"{""Iban"":""""}"},
            new object[] {@"{}"}
        };
        [Theory]
        [MemberData(nameof(invalidData))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_ValidDataWhenServiceError_IsNotSuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Iban"":""IR2""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                      <rsCode>DE_44</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>سپرده ای با این شماره شبا یافت نشد</errorMessage>
                                                      <responseTimeMillis>3323</responseTimeMillis>
                                                      <requestDateTime>1400/05/11-08:20.51.966</requestDateTime>
                                                      <responseDateTime>1400/05/11-08:20.55.289</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_ValidData_IsSuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Iban"":""IR290570000101000001234001""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositIbanVO>
                                                      <depositNumber>1.10.1234.1</depositNumber>
                                                      <newIban>IR290570000101000001234001</newIban>
                                                      <title>سپرده حقيقي سرمايه گذاري كوتاه مدت حقيقي7- ريالی مونا حداد</title>
                                                      <rsCode>DE_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>7519</responseTimeMillis>
                                                      <requestDateTime>1400/05/10-15:17.25.451</requestDateTime>
                                                      <responseDateTime>1400/05/10-15:17.32.970</responseDateTime>
                                                    </com.fanap.business.deposit.service.valueobjects.DepositIbanVO> ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
