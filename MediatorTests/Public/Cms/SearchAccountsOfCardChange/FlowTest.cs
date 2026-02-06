using Mediator.In.Cms.SearchAccountsOfCardChange.Models;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.SearchAccountsOfCardChange
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Cms.SearchAccountsOfCardChange.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Cms.SearchAccountsOfCardChange.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCmsResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenCardNotFound_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCmsResponse_CardNotFound();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
            }

            #region
            private string GenerateSuccessCmsResponse()
            {
                return @"<com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportListVO>
  <rsCode>Success</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <accountsOfCardChangeReportVOService>
    <com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportVOService>
      <cardPAN>5022295400002738</cardPAN>
      <personnelName>مدير سيستم مدير سيستم</personnelName>
      <applyDate>1400/12/23</applyDate>
      <applyTime>17:35:00</applyTime>
      <deletedSubsidiaryAccountStrList/>
      <addedSubsidiaryAccountStrList/>
      <oldMainAccountStr></oldMainAccountStr>
      <newMainAccountStr>202.9897.117117.10</newMainAccountStr>
    </com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportVOService>
    <com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportVOService>
      <cardPAN>5022295400002738</cardPAN>
      <personnelName>مدير سيستم مدير سيستم</personnelName>
      <applyDate>1401/01/23</applyDate>
      <applyTime>09:45:27</applyTime>
      <deletedSubsidiaryAccountStrList/>
      <addedSubsidiaryAccountStrList>
        <string>حساب هاي فرعي اضافه شده : </string>
        <string>202.9897.117117.9</string>
      </addedSubsidiaryAccountStrList>
      <oldMainAccountStr></oldMainAccountStr>
      <newMainAccountStr></newMainAccountStr>
    </com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportVOService>
    <com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportVOService>
      <cardPAN>5022295400002738</cardPAN>
      <personnelName>مدير سيستم مدير سيستم</personnelName>
      <applyDate>1401/01/23</applyDate>
      <applyTime>09:46:52</applyTime>
      <deletedSubsidiaryAccountStrList/>
      <addedSubsidiaryAccountStrList/>
      <oldMainAccountStr>202.9897.117117.10</oldMainAccountStr>
      <newMainAccountStr>202.9897.117117.9</newMainAccountStr>
    </com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportVOService>
    <com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportVOService>
      <cardPAN>5022295400002738</cardPAN>
      <personnelName>مدير سيستم مدير سيستم</personnelName>
      <applyDate>1401/01/23</applyDate>
      <applyTime>09:46:57</applyTime>
      <deletedSubsidiaryAccountStrList>
        <string>حساب هاي فرعي حذف شده : </string>
        <string>202.9897.117117.9</string>
      </deletedSubsidiaryAccountStrList>
      <addedSubsidiaryAccountStrList>
        <string>حساب هاي فرعي اضافه شده : </string>
        <string>202.9897.117117.7</string>
        <string>203.20.117117.1</string>
      </addedSubsidiaryAccountStrList>
      <oldMainAccountStr></oldMainAccountStr>
      <newMainAccountStr></newMainAccountStr>
    </com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportVOService>
  </accountsOfCardChangeReportVOService>
</com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportListVO>";
            }

            private string GenerateUnSuccessCmsResponse_CardNotFound()
            {
                return @"<com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportListVO>
  <rsCode>BusinessException</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>General</inputData>
  <message>کارت يافت نشد : شماره کارت = 50O22295400002738</message>
  <coreRSCode></coreRSCode>
</com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportListVO>";
            }
            #endregion
        }
    }
}
