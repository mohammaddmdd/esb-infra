using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.BlockDepositAmount;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sepordeh.BlockDepositAmount
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.BlockDepositAmount.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.BlockDepositAmount.Mediator>
        {
            public OutflowTest()
            {
                DispatcherMessage.MediatorNamespaces = new List<string>{ "test"};
            }
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.Transactions.Add(new Transaction<DepositStateChangesTransaction>("", DispatcherMessage.ClientId, new DepositStateChangesTransaction(), TransactionKind.BlockDeposit));
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenDuplicatedTransactionId_ReturnUnsuccess()
            {
                DispatcherMessage.Transactions.Add(new Transaction<DepositStateChangesTransaction>("", DispatcherMessage.ClientId, new DepositStateChangesTransaction(), TransactionKind.BlockDeposit));
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.NotEqual(1, result.RsCode);
            }

            #region
            private string GenerateSuccessResponse()
            {
                return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues>
    <entry>
      <string>blockOrUnBlockLetterId</string>
      <string>19014983136</string>
    </entry>
  </otherValues>
  <errorMessage></errorMessage>
  <responseTimeMillis>42202</responseTimeMillis>
  <requestDateTime>1400/07/27-15:42.33.069</requestDateTime>
  <responseDateTime>1400/07/27-15:43.15.271</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            }

            private string GenerateUnSuccessResponse()
            {
                return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>GE_98</rsCode>
  <transactionCode>0.0.0.0:8080$11816_1634644651284_admin_10.20.11.73_1</transactionCode>
  <otherValues>
    <entry>
      <string>serviceTransactionDate</string>
      <string>1400/07/27</string>
    </entry>
  </otherValues>
  <errorMessage>شناسه منحصر به فرد سرویس تکراری است.</errorMessage>
  <responseTimeMillis>3588</responseTimeMillis>
  <requestDateTime>1400/07/27-16:02.41.119</requestDateTime>
  <responseDateTime>1400/07/27-16:02.44.707</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            }
            #endregion
        }
    }
}
