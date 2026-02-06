using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.AssuranceSearchIb
{
    public class FlowTest : MediatorInitializer<Mediator.Core.AssuranceSearchIb.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Serial"":""55087""}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.SearchAssuranceVO>
                                                  <mortgagePrice>100000000</mortgagePrice>
                                                  <assuranceType>ملکی</assuranceType>
                                                  <assurancePrice>100000000</assurancePrice>
                                                  <currencySwiftCode>IRR</currencySwiftCode>
                                                  <usedMortgagePrice>0</usedMortgagePrice>
                                                  <branchCode>1</branchCode>
                                                  <assuranceTypeCode>663</assuranceTypeCode>
                                                  <rsCode>LO_01</rsCode>
                                                  <transactionCode>-1</transactionCode>
                                                  <otherValues/>
                                                  <errorMessage></errorMessage>
                                                  <responseTimeMillis>6583</responseTimeMillis>
                                                  <requestDateTime>1399/06/06-09:34.06.057</requestDateTime>
                                                  <responseDateTime>1399/06/06-09:34.12.640</responseDateTime>
                                                </com.fanap.business.loan.valueobjects.SearchAssuranceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_InvalidData_GeneralVO()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Serial"":""0000""}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                    <rsCode> EXCEPTION</rsCode>
                    <transactionCode> -1 </transactionCode>
                    <otherValues />
                    <errorMessage> NumberFormatException while trying to cast { request.CustomerNumber}
                                to java.lang.Long for customerNumber</errorMessage>
                    <responseTimeMillis> 22183 </responseTimeMillis>
                    <requestDateTime> 1399 / 06 / 06 - 11:01.02.436 </requestDateTime>
                    <responseDateTime> 1399 / 06 / 06 - 11:01.24.619 </responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task AssuranceSearchIb_WhenSerialIsempty_ReturnMediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Serial"":""""}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

    }
}
