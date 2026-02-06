using Mediator.In.Core.ReceiveInstallmentOffline.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.ReceiveInstallmentOffline
{
    public class InflowTest : MediatorInitializer<Mediator.In.Core.ReceiveInstallmentOffline.Mediator>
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
    }
    public class OutflowTest : MediatorInitializer<Mediator.In.Core.ReceiveInstallmentOffline.Mediator>
    {
        [Fact]
        public async Task Mediator_WhenDataIsValid_RerurnSuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
            var transaction = new Transaction<InstallmentPaymentTransaction>("", DispatcherMessage.ClientId, new InstallmentPaymentTransaction(), TransactionKind.InstallmentOffline);
            DispatcherMessage.Transactions.Add(transaction);
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(1, result.RsCode);
        }
        [Fact]
        public async Task Mediator_WhenDataIsInValid_ReturnUnsuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
            var transaction = new Transaction<InstallmentPaymentTransaction>("", DispatcherMessage.ClientId, new InstallmentPaymentTransaction(), TransactionKind.InstallmentOffline);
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
            return @"<list>
                      <com.fanap.business.loan.valueobjects.SearchLoanFileVO>
                        <installmentVOs/>
                        <rsCode>LO_01</rsCode>
                        <transactionCode>0.0.0.0:443$2361_1638273915816_admin_10.100.8.217_1</transactionCode>
                        <otherValues/>
                        <errorMessage></errorMessage>
                        <responseTimeMillis>4877</responseTimeMillis>
                        <requestDateTime>1400/09/09-12:05.11.721</requestDateTime>
                        <responseDateTime>1400/09/09-12:05.16.598</responseDateTime>
                      </com.fanap.business.loan.valueobjects.SearchLoanFileVO>
                    </list>";
        }
        private string GenerateUnSuccessCoreResponse()
        {
            return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>SERVICE_EXCEPTION</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage>شماره حساب/شماره سپرده خالی است.</errorMessage>
                      <responseTimeMillis>17</responseTimeMillis>
                      <requestDateTime>1400/09/09-14:51.52.485</requestDateTime>
                      <responseDateTime>1400/09/09-14:51.52.502</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
        #endregion
    }
}
