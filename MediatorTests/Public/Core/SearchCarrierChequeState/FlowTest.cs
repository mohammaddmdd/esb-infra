using Mediator.In.Core.RevokeLoan.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchCarrierChequeState
{
    public class InflowTest : MediatorInitializer<Mediator.In.Core.SearchCarrierChequeState.Mediator>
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
    public class OutflowTest : MediatorInitializer<Mediator.In.Core.SearchCarrierChequeState.Mediator>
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
 <chequeNumber>1400/20106</chequeNumber>
 <chequeDate>1400/06/28</chequeDate>
 <chequeAmount>9000</chequeAmount>
 <chequeState> واگذاری داخلی</chequeState>
 <lastRequestState>تایید شده</lastRequestState>
 <lastRequestStateDate>1400/06/27</lastRequestStateDate>
 <totalCount>94</totalCount>
 <rsCode>CHQ_1</rsCode>
 <transactionCode>-1</transactionCode>
 <otherValues/>
 <errorMessage>عملیات با موفقیت انجام شد.</errorMessage>
 <responseTimeMillis>16536</responseTimeMillis>
 <requestDateTime>1400/10/04-11:52.41.131</requestDateTime>
 <responseDateTime>1400/10/04-11:52.57.667</responseDateTime>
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
