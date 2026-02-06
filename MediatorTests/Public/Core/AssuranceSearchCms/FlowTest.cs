using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.AssuranceSearchCms
{
    public class FlowTest : MediatorInitializer<Mediator.Core.AssuranceSearchCms.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Serial"":""104735""}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.SearchAssuranceVO>
                                  <customerName>اکبر اکبري يزدآبادي</customerName>
                                  <customerNumber>10074</customerNumber>
                                  <mortgageDate>1399/04/21</mortgageDate>
                                  <mortgageDuration>12</mortgageDuration>
                                  <remainingPrice>9000000</remainingPrice>
                                  <assuranceType>ملکی</assuranceType>
                                  <assurancePrice>10000000</assurancePrice>
                                  <isSpecial>false</isSpecial>
                                  <assuranceUsageVOs>
                                    <com.fanap.business.loan.valueobjects.SearchAssuranceUsageVO>
                                      <system>LOAN</system>
                                      <identifier>1-1414-10074-23</identifier>
                                    </com.fanap.business.loan.valueobjects.SearchAssuranceUsageVO>
                                    <com.fanap.business.loan.valueobjects.SearchAssuranceUsageVO>
                                      <system>ASSURANCE</system>
                                      <identifier>104736</identifier>
                                    </com.fanap.business.loan.valueobjects.SearchAssuranceUsageVO>
                                  </assuranceUsageVOs>
                                  <currencySwiftCode>IRR</currencySwiftCode>
                                  <assuranceTypeCode>4</assuranceTypeCode>
                                  <rsCode>LO_01</rsCode>
                                  <transactionCode>-1</transactionCode>
                                  <otherValues/>
                                  <errorMessage></errorMessage>
                                  <responseTimeMillis>19890</responseTimeMillis>
                                  <requestDateTime>1399/05/21-14:54.07.808</requestDateTime>
                                  <responseDateTime>1399/05/21-14:54.27.698</responseDateTime>
                                </com.fanap.business.loan.valueobjects.SearchAssuranceVO>
                                ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_InvalidData_GeneralVO()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Serial"":""0000""}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.SearchAssuranceVO>
                      <rsCode>LO_1069</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage>هیچ وثیقه/موضوع مورد وام یافت نشد.</errorMessage>
                      <responseTimeMillis>3422</responseTimeMillis>
                      <requestDateTime>1400/12/02-12:15.37.327</requestDateTime>
                      <responseDateTime>1400/12/02-12:15.40.749</responseDateTime>
                    </com.fanap.business.loan.valueobjects.SearchAssuranceVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task AssuranceSearchCms_WhenSerialIsNull_ReturnMediatorException()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'Serial' : ''}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
    }
}

