using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.AssuranceSearchErp
{
    public class FlowTest : MediatorInitializer<Mediator.Core.AssuranceSearchErp.Mediator>
    {
        [Fact]
        public async Task Mediator_validData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""10074"",""AssuranceTypeCode"":""4""}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.SearchAssuranceVO>
                              <assuranceVOs>
                                <com.fanap.business.loan.valueobjects.AssuranceVO>
                                  <serial>29529</serial>
                                  <remainingPrice>94679034</remainingPrice>
                                  <assurancePrice>100000000</assurancePrice>
                                  <mortgagePrice>100000000</mortgagePrice>
                                  <assuranceTypeName>سند ملک ترهيني</assuranceTypeName>
                                  <assuranceTypeCode>12</assuranceTypeCode>
                                  <usedMortgagePrice>5320966</usedMortgagePrice>
                                  <actualUsedMortgagePrice>5320966</actualUsedMortgagePrice>
                                  <mortgageDuration>24</mortgageDuration>
                                  <estateMainPlaqueNumber>1</estateMainPlaqueNumber>
                                  <estateSecondaryPlaqueNumber>1</estateSecondaryPlaqueNumber>
                                  <currencySwiftCode>IRR</currencySwiftCode>
                                  <createDate>1398/03/02</createDate>
                                </com.fanap.business.loan.valueobjects.AssuranceVO>
                                <com.fanap.business.loan.valueobjects.AssuranceVO>
                                  <serial>29532</serial>
                                  <remainingPrice>98999999</remainingPrice>
                                  <assurancePrice>100000000</assurancePrice>
                                  <mortgagePrice>100000000</mortgagePrice>
                                  <assuranceTypeName>سند ملک ترهيني</assuranceTypeName>
                                  <assuranceTypeCode>12</assuranceTypeCode>
                                  <usedMortgagePrice>1000001</usedMortgagePrice>
                                  <actualUsedMortgagePrice>1000001</actualUsedMortgagePrice>
                                  <mortgageDuration>24</mortgageDuration>
                                  <estateMainPlaqueNumber>1265</estateMainPlaqueNumber>
                                  <estateSecondaryPlaqueNumber>123</estateSecondaryPlaqueNumber>
                                  <currencySwiftCode>IRR</currencySwiftCode>
                                  <createDate>1398/03/02</createDate>
                                </com.fanap.business.loan.valueobjects.AssuranceVO>
                                <com.fanap.business.loan.valueobjects.AssuranceVO>
                                  <serial>29536</serial>
                                  <remainingPrice>98000000</remainingPrice>
                                  <assurancePrice>100000000</assurancePrice>
                                  <mortgagePrice>100000000</mortgagePrice>
                                  <assuranceTypeName>سند ملک ترهيني</assuranceTypeName>
                                  <assuranceTypeCode>12</assuranceTypeCode>
                                  <usedMortgagePrice>2000000</usedMortgagePrice>
                                  <actualUsedMortgagePrice>2000000</actualUsedMortgagePrice>
                                  <mortgageDuration>24</mortgageDuration>
                                  <estateMainPlaqueNumber>1</estateMainPlaqueNumber>
                                  <estateSecondaryPlaqueNumber>1</estateSecondaryPlaqueNumber>
                                  <currencySwiftCode>IRR</currencySwiftCode>
                                  <createDate>1398/03/02</createDate>
                                </com.fanap.business.loan.valueobjects.AssuranceVO>
                                <com.fanap.business.loan.valueobjects.AssuranceVO>
                                  <serial>29537</serial>
                                  <remainingPrice>99999800</remainingPrice>
                                  <assurancePrice>100000000</assurancePrice>
                                  <mortgagePrice>100000000</mortgagePrice>
                                  <assuranceTypeName>سند ملک ترهيني</assuranceTypeName>
                                  <assuranceTypeCode>12</assuranceTypeCode>
                                  <usedMortgagePrice>200</usedMortgagePrice>
                                  <actualUsedMortgagePrice>200</actualUsedMortgagePrice>
                                  <mortgageDuration>24</mortgageDuration>
                                  <estateMainPlaqueNumber>1</estateMainPlaqueNumber>
                                  <estateSecondaryPlaqueNumber>1</estateSecondaryPlaqueNumber>
                                  <currencySwiftCode>IRR</currencySwiftCode>
                                  <createDate>1398/03/02</createDate>
                                </com.fanap.business.loan.valueobjects.AssuranceVO>
                              </assuranceVOs>
                              <rsCode>LO_01</rsCode>
                              <transactionCode>-1</transactionCode>
                              <otherValues/>
                              <errorMessage></errorMessage>
                              <responseTimeMillis>21528</responseTimeMillis>
                              <requestDateTime>1399/06/08-11:18.15.110</requestDateTime>
                              <responseDateTime>1399/06/08-11:18.36.638</responseDateTime>
                            </com.fanap.business.loan.valueobjects.SearchAssuranceVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidData_GenerealVO()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""10074"",""AssuranceTypeCode"":""4""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                    <rsCode>EXCEPTION</rsCode>
                    <transactionCode>-1</transactionCode>
                    <otherValues/>
                    <errorMessage>NumberFormatException while trying to cast { request.CustomerNumber}
                                to java.lang.Long for customerNumber</errorMessage>
                    <responseTimeMillis>22183</responseTimeMillis>
                    <requestDateTime>1399/05/07-11:01.02.436</requestDateTime>
                    <responseDateTime>1399/05/07-11:01.24.619</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyInput_ThrowsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":"""",""AssuranceTypeCode"":""""}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
    }
}
