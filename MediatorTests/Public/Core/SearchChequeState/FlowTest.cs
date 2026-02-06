using Mediator.In.Core.SearchChequeState.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;


namespace MediatorTests.Public.Core.SearchChequeState
{
    public class InflowTest : MediatorInitializer<Mediator.In.Core.SearchChequeState.Mediator>
    {

        [Theory]
        [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InvalidData_ESBThrowException(object input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Assert.ThrowsAsync<MediatorException>((Func<Task>)(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }));
        }
    }
    public class OutflowTest : MediatorInitializer<Mediator.In.Core.SearchChequeState.Mediator>
    {
        [Fact]
        public async Task Mediator_WhenDataIsValid_RerurnSuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateCoreSuccessResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(1, result.RsCode);
        }
        [Fact]
        public async Task Mediator_WhenDataIsInValid_ReturnUnsuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateCoreUnSuccessResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
            Assert.NotNull(result);
            Assert.False(result.IsSuccess);
            Assert.Equal(1122, result.RsCode);
        }
        #region
        private string GenerateCoreSuccessResponse()
        {
            return @"<list>
                      <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
                        <bankCode>57</bankCode>
                        <bankName>پاسارگاد</bankName>
                        <chequeNumber>388/72</chequeNumber>
                        <chequeDate>1400/09/10</chequeDate>
                        <chequeAmount>10000</chequeAmount>
                        <chequeState> واگذاری داخلی</chequeState>
                        <lastRequestState>تایید شده</lastRequestState>
                        <lastRequestStateDate>1400/10/01</lastRequestStateDate>
                        <totalCount>1</totalCount>
                        <rsCode>CHQ_1</rsCode>
                        <transactionCode>-1</transactionCode>
                        <otherValues/>
                        <errorMessage>عملیات با موفقیت انجام شد.</errorMessage>
                        <responseTimeMillis>59326</responseTimeMillis>
                        <requestDateTime>1400/10/08-08:49.39.043</requestDateTime>
                        <responseDateTime>1400/10/08-08:50.38.369</responseDateTime>
                      </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
                    </list>";
        }
        private string GenerateCoreUnSuccessResponse()
        {
            return @"<list/>";
        }
        #endregion
    }
}
