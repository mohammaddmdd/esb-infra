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

namespace MediatorTests.Public.Core.RevokeLoan
{
    public class InflowTest : MediatorInitializer<Mediator.In.Core.RevokeLoan.Mediator>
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
    public class OutflowTest : MediatorInitializer<Mediator.In.Core.RevokeLoan.Mediator>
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
            Assert.Equal(0, result.RsCode);
        }
        #region
        private string GenerateCoreSuccessResponse()
        {
            return @"<list>
                          <com.fanap.business.loan.valueobjects.SearchLoanFileVO>
                            <installmentVOs/>
                            <rsCode>LO_01</rsCode>
                            <transactionCode>-1</transactionCode>
                            <otherValues/>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>24289</responseTimeMillis>
                            <requestDateTime>1400/08/24-17:01.49.211</requestDateTime>
                            <responseDateTime>1400/08/24-17:01.53.408</responseDateTime>
                          </com.fanap.business.loan.valueobjects.SearchLoanFileVO>
                        </list>";
        }
        private string GenerateCoreUnSuccessResponse()
        {
            return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>LO_1281</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage>پرونده ای با این شماره وجود ندارد</errorMessage>
                      <responseTimeMillis>46</responseTimeMillis>
                      <requestDateTime>1400/08/19-11:11.59.450</requestDateTime>
                      <responseDateTime>1400/08/19-11:11.59.496</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
        #endregion
    }
}
