using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Core.BatchDepositsAmount
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.BachDepositsAmount.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""DepositNumber"":"""",""IsoCode"":"""",""Date"":""""}"},
            new object[] {@"{""DepositNumber"":"""",""IsoCode"":""364"",""Date"":""1399/04/10""}"},
            new object[] {@"{""DepositNumber"":""1.10.22036.3"",""IsoCode"":""364"",""Date"":""1399/04/10""}"},
            new object[] {@"{""DepositNumber"":""1.10.22036.3"",""IsoCode"":""364"",""Date"":""""}"},
            new object[] {@"{""DepositNumber"":""1.10.22036.3"",""IsoCode"":""364"",""Date"":""1400/06/20""}"},
            new object[] {@"{""DepositNumber"":""1.10.22036.3"",""IsoCode"":""364"",""Date"":""1400""}"},
            new object[] {@"{""DepositNumber"":""1.10.22036.3"",""IsoCode"":""abcd"",""Date"":""1400""}"},

        };
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumber"":""1.10.22036.3"",""Date"":""1399/04/24""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.deposit.valueobjects.DepositRemainingInfoResultVO>
  <currentAmount>0</currentAmount>
  <currentWithrawAmount>0</currentWithrawAmount>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>47206</responseTimeMillis>
  <requestDateTime>1400/05/16-09:21.30.293</requestDateTime>
  <responseDateTime>1400/05/16-09:22.17.499</responseDateTime>
</com.fanap.business.deposit.valueobjects.DepositRemainingInfoResultVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task Mediator_WhenDepositNumberIsWrong_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumber"":""1.10.22036"",""Date"":""1399/04/24""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.DepositRemainingInfoResultVO>
  <rsCode>DE_06</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>سپرده ای با شماره 1.10.22036 وجود ندارد.</errorMessage>
  <responseTimeMillis>3525</responseTimeMillis>
  <requestDateTime>1400/05/16-09:22.54.253</requestDateTime>
  <responseDateTime>1400/05/16-09:22.57.778</responseDateTime>
</com.fanap.business.deposit.valueobjects.DepositRemainingInfoResultVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("سپرده ای با شماره", endpointResponse);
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
