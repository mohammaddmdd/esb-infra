using Mediator.In.Cms.ChangeBranchCard.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.ChangeBranchCard
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Cms.ChangeBranchCard.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Cms.ChangeBranchCard.Mediator>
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
            public async Task Mediator_WheneMainAccountNumberAndBranchCodeDoNotMatch_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCmsResponseWheneMainAccountNumberAndBranchCodeDoNotMatch();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);


                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            [Fact]
            public async Task Mediator_GenerateUnSuccessCmsResponseWhenInvalidNewBranchCode_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCmsResponseWhenInvalidNewBranchCode();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);


                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenInvalidOldBranchCode_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCmsResponseWhenInvalidOldBranchCode();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);


                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessCmsResponse()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
  <rsCode>Success</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
</com.fanap.cms.service.valueobjects.ResponseVO>";
            }

            private string GenerateUnSuccessCmsResponseWheneMainAccountNumberAndBranchCodeDoNotMatch()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
  <rsCode>MustBeEqual</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>MainAccountNumber</inputData>
  <message>شماره سپرده و کد شعبه همخوانی ندارند</message>
  <coreRSCode></coreRSCode>
</com.fanap.cms.service.valueobjects.ResponseVO>";
            }

            private string GenerateUnSuccessCmsResponseWhenInvalidNewBranchCode()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
  <rsCode>InvalidInputData</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>NewBranchCode</inputData>
  <message>کد شعبه جدید نامعتبر است</message>
  <coreRSCode></coreRSCode>
</com.fanap.cms.service.valueobjects.ResponseVO>";
            }

            private string GenerateUnSuccessCmsResponseWhenInvalidOldBranchCode()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
  <rsCode>InvalidInputData</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>BranchCode</inputData>
  <message>کد شعبه قدیمی نامعتبر است</message>
  <coreRSCode></coreRSCode>
</com.fanap.cms.service.valueobjects.ResponseVO>";
            }
            #endregion
        }
    }
}
