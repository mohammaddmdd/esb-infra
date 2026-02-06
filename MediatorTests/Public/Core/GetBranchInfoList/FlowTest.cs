using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.GetBranchInfoList.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetBranchInfoList
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.GetBranchInfoList.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.GetBranchInfoList.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenBankCodeIsInvalid_ReturnUnsuccess()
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
                return @"<com.fanap.business.management.valueobjects.BranchesInfoServiceResultVO>
  <branchesInfoServiceVOList>
    <com.fanap.business.management.valueobjects.BranchesInfoServiceVO>
      <branchCode>99999</branchCode>
      <branchName>تست</branchName>
      <phoneNumber>021</phoneNumber>
      <samCode>9517533</samCode>
    </com.fanap.business.management.valueobjects.BranchesInfoServiceVO>
    <com.fanap.business.management.valueobjects.BranchesInfoServiceVO>
      <branchCode>17</branchCode>
      <branchName>قزوین</branchName>
      <phoneNumber>02833242181</phoneNumber>
      <postalCode>3413664338</postalCode>
      <samCode>1500017</samCode>
    </com.fanap.business.management.valueobjects.BranchesInfoServiceVO>
    <com.fanap.business.management.valueobjects.BranchesInfoServiceVO>
      <branchCode>850</branchCode>
      <branchName>بنی هاشم اهواز</branchName>
      <phoneNumber>06133776980</phoneNumber>
      <postalCode>6143655739</postalCode>
      <samCode>1500850</samCode>
    </com.fanap.business.management.valueobjects.BranchesInfoServiceVO>
  </branchesInfoServiceVOList>
  <rsCode>MA_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>35584</responseTimeMillis>
  <requestDateTime>1400/09/01-13:38.52.824</requestDateTime>
  <responseDateTime>1400/09/01-13:39.28.408</responseDateTime>
</com.fanap.business.management.valueobjects.BranchesInfoServiceResultVO>";
            }

            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.management.valueobjects.BranchesInfoServiceResultVO>
  <rsCode>-1</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>برای این کد بانکی ثبت نگردیده است
برای این کد بانکی ثبت نگردیده است</errorMessage>
  <responseTimeMillis>43275</responseTimeMillis>
  <requestDateTime>1400/09/01-13:54.31.513</requestDateTime>
  <responseDateTime>1400/09/01-13:55.14.788</responseDateTime>
</com.fanap.business.management.valueobjects.BranchesInfoServiceResultVO>";
            }
            #endregion
        }
    }
}
