using Mediator.In.Core.BlockDepositNegativeAmount.Model;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.BlockDepositNegativeAmount
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.BlockDepositNegativeAmount.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowDataWithRequestModel), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidDataWithRequestModel_ESBThrowException(object input)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowDataWithoutRequestModel), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidDataWithoutRequestModel_ESBThrowException(object input)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.BlockDepositNegativeAmount.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                var transaction = new Transaction<DepositStateChangesTransaction>("", DispatcherMessage.ClientId, new DepositStateChangesTransaction(), TransactionKind.NegativeBlockDeposit);
                DispatcherMessage.Transactions.Add(transaction);
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenCustomerNumberIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                var transaction = new Transaction<DepositStateChangesTransaction>("", DispatcherMessage.ClientId, new DepositStateChangesTransaction(), TransactionKind.NegativeBlockDeposit);
                DispatcherMessage.Transactions.Add(transaction);
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
            #region
            private string GenerateSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                          <rsCode>DE_01</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues>
                            <entry>
                              <string>blockOrUnBlockLetterId</string>
                              <string>19001204171</string>
                            </entry>
                          </otherValues>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>5273</responseTimeMillis>
                          <requestDateTime>1400/07/20-12:40.43.297</requestDateTime>
                          <responseDateTime>1400/07/20-12:40.48.570</responseDateTime>
                        </com.fanap.business.deposit.valueobjects.GeneralVO>";
            }
            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                          <rsCode>DE_40</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage>اطلاعات نامه را کامل وارد کنید.</errorMessage>
                          <responseTimeMillis>4165</responseTimeMillis>
                          <requestDateTime>1400/07/20-12:45.37.872</requestDateTime>
                          <responseDateTime>1400/07/20-12:45.42.037</responseDateTime>
                        </com.fanap.business.deposit.valueobjects.GeneralVO>";
            }
            #endregion
        }
    }
}

