using System;
using System.Collections.Generic;
using System.Text;
using UnitTest.Infrastructure;
using Mediator.Core.GetBailInfo.Models;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.BTM.Helpers;
using Newtonsoft.Json;

namespace MediatorTests.Public.Core.GetBailInfo
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.Core.GetBailInfo.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.Core.GetBailInfo.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.ApiOptions.Add("BankName", "Pasargad");
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccessForTaavon()
            {
                DispatcherMessage.ApiOptions.Add("BankName", "Taavon");
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
                Assert.IsType<TaavonResult>(result.ResultData);
            }

            [Fact]
            public async Task Mediator_WhenDocumentNotFound_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessCoreResponse()
            {
                return @"<com.fanap.business.lc.valueobjects.AuthenticityOfGuaranteeVO>
                      <guaranteeTypeCode>8320</guaranteeTypeCode>
                      <guaranteeTypeName>شرکت در مناقصه</guaranteeTypeName>
                      <guaranteeCode>1.8320.10006.14</guaranteeCode>
                      <cost>100</cost>
                      <issueDate>1397/09/10</issueDate>
                      <expireDate>1397/12/20</expireDate>
                      <stakeHolder>شرکت داتين</stakeHolder>
                      <description>شرکت داتين</description>
                      <branchCode>1</branchCode>
                      <branchName>ستاد</branchName>
                      <guaranteeStatusValue>مشروط</guaranteeStatusValue>
                      <guaranteeStatusCode>FILE_CONDITIONAL</guaranteeStatusCode>
                      <guaranteeFileStepValue>فعال</guaranteeFileStepValue>
                      <guaranteeFileStepCode>ACTIVE</guaranteeFileStepCode>
                      <guaranteeCurrencyName>ريال</guaranteeCurrencyName>
                      <guaranteeCurrencyCode>IRR</guaranteeCurrencyCode>
                      <centralBankCode>5070246906277199</centralBankCode>
                      <customerName>منصوره صادقي</customerName>
                      <customerAddress>محل سکونت - آذربايجان شرقي - باکو - جنت اباد -   پلاک 12</customerAddress>
                      <rsCode>GF_01</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage></errorMessage>
                      <responseTimeMillis>1201</responseTimeMillis>
                      <requestDateTime>1399/04/21-19:08.58.857</requestDateTime>
                      <responseDateTime>1399/04/21-19:09.00.058</responseDateTime>
                    </com.fanap.business.lc.valueobjects.AuthenticityOfGuaranteeVO>";
            }

            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.lc.valueobjects.AuthenticityOfGuaranteeVO>
                                              <rsCode>GF_02</rsCode>
                                              <transactionCode>-1</transactionCode>
                                              <otherValues/>
                                              <errorMessage>پرونده با این شماره یافت نشد</errorMessage>
                                              <responseTimeMillis>8362</responseTimeMillis>
                                              <requestDateTime>1399/04/21-17:54.21.407</requestDateTime>
                                              <responseDateTime>1399/04/21-17:54.29.769</responseDateTime>
                                            </com.fanap.business.lc.valueobjects.AuthenticityOfGuaranteeVO>";
            }
            #endregion
        }
    }
}
