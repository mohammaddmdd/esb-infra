using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Core.BatchGetDepositsAmount
{
    public class FlowTest : MediatorInitializer<Mediator.Core.BatchGetDepositsAmount.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""depositList"":"""",""swiftCode"":""""}"},
            new object[] {@"{""depositList"":[""1.9063.36151.1"",""1.9063.36151.2"",""1.9063.36151.3""],""swiftCode"":"""" }"},
            new object[] {@"{""depositList"":"""",""swiftCode"":""IRR""}"},
        };
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""depositList"":[""1.9063.36151.1"",""1.9063.36151.2"",""1.9063.36151.3""],""swiftCode"":""IRR""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.deposit.service.valueobjects.DepositTotalAmountVO>
  <totalCurrentAmount>27077393183</totalCurrentAmount>
  <totalCurrentWithdrawAmount>27077343913</totalCurrentWithdrawAmount>
  <depositDetailAmountList>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>1.9063.36151.1</depositNumber>
      <currentAmount>76412636</currentAmount>
      <currentWithdrawAmount>76392636</currentWithdrawAmount>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>1.9063.36151.2</depositNumber>
      <currentAmount>29270</currentAmount>
      <currentWithdrawAmount>0</currentWithdrawAmount>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>1.9063.36151.3</depositNumber>
      <currentAmount>27000951277</currentAmount>
      <currentWithdrawAmount>27000951277</currentWithdrawAmount>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
  </depositDetailAmountList>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3307</responseTimeMillis>
  <requestDateTime>1399/12/27-09:30.20.109</requestDateTime>
  <responseDateTime>1399/12/27-09:30.23.416</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DepositTotalAmountVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_WhenSwiftCodeIsDifferent_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""depositList"":[""1.9063.36151.1"",""1.9063.36151.2"",""1.9063.36151.3""],""swiftCode"":""IRRS""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositTotalAmountVO>
  <totalCurrentAmount>27000980547</totalCurrentAmount>
  <totalCurrentWithdrawAmount>27000951277</totalCurrentWithdrawAmount>
  <depositDetailAmountList>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>1.8788.10018.1</depositNumber>
      <errorMessage>سپرده با شماره 1.8788.10018.1 مجاز به انجام عملیات با ارز مذکور نیست.</errorMessage>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>1.9063.36151.2</depositNumber>
      <currentAmount>29270</currentAmount>
      <currentWithdrawAmount>0</currentWithdrawAmount>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>1.9063.36151.3</depositNumber>
      <currentAmount>27000951277</currentAmount>
      <currentWithdrawAmount>27000951277</currentWithdrawAmount>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
  </depositDetailAmountList>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>2449</responseTimeMillis>
  <requestDateTime>1399/12/27-10:24.22.088</requestDateTime>
  <responseDateTime>1399/12/27-10:24.24.537</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DepositTotalAmountVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("مجاز به انجام عملیات با ارز مذکور نیست", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenSwiftCodeIsWrong_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""depositList"":[""1.9063.36151.1"",""1.9063.36151.2"",""1.9063.36151.3""],""swiftCode"":""IRRS""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositTotalAmountVO>
  <totalCurrentAmount>0</totalCurrentAmount>
  <totalCurrentWithdrawAmount>0</totalCurrentWithdrawAmount>
  <depositDetailAmountList>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>1.120.10000002.1</depositNumber>
      <errorMessage>ارز مقداری ندارد.</errorMessage>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>1.9063.36151.2</depositNumber>
      <errorMessage>ارز مقداری ندارد.</errorMessage>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>1.9063.36151.3</depositNumber>
      <errorMessage>ارز مقداری ندارد.</errorMessage>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>36151.3</depositNumber>
      <errorMessage>سپرده ای با شماره 36151.3 وجود ندارد.</errorMessage>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
  </depositDetailAmountList>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>5772</responseTimeMillis>
  <requestDateTime>1400/01/18-16:03.39.850</requestDateTime>
  <responseDateTime>1400/01/18-16:03.45.622</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DepositTotalAmountVO>
";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("ارز مقداری ندارد", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenDepositNumberIsWrong_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""depositList"":[""1.8788.10018.1.9063.36151.2"",""1.9063.36151.3""],""swiftCode"":""IRR""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositTotalAmountVO>
  <totalCurrentAmount>27000951277</totalCurrentAmount>
  <totalCurrentWithdrawAmount>27000951277</totalCurrentWithdrawAmount>
  <depositDetailAmountList>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>1.8788.10018.1.9063.36151.2</depositNumber>
      <errorMessage>سپرده ای با شماره 1.8788.10018.1.9063.36151.2 وجود ندارد.</errorMessage>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>1.9063.36151.3</depositNumber>
      <currentAmount>27000951277</currentAmount>
      <currentWithdrawAmount>27000951277</currentWithdrawAmount>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
  </depositDetailAmountList>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>2714</responseTimeMillis>
  <requestDateTime>1399/12/27-10:20.25.982</requestDateTime>
  <responseDateTime>1399/12/27-10:20.28.696</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DepositTotalAmountVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("سپرده ای با شماره", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenDepositNumberIsClosed_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""depositList"":[""1.7600.10018.1""],""swiftCode"":""IRR""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.DepositTotalAmountVO>
  <totalCurrentAmount>0</totalCurrentAmount>
  <totalCurrentWithdrawAmount>0</totalCurrentWithdrawAmount>
  <depositDetailAmountList>
    <com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
      <depositNumber>1.7600.10018.1</depositNumber>
      <errorMessage>سپرده با شماره 1.7600.10018.1 غیر فعال است.</errorMessage>
    </com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO>
  </depositDetailAmountList>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>2870</responseTimeMillis>
  <requestDateTime>1400/01/08-14:47.47.569</requestDateTime>
  <responseDateTime>1400/01/08-14:47.50.439</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DepositTotalAmountVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("غیر فعال است", endpointResponse);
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
