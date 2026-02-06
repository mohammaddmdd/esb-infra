using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Mediators.Core.Modiriat.PersonnelAccessibleUsecase.Builders.ResponseModelBuilder;
using System.Collections.Generic;
using System.Xml.Linq;
using Test.Unit.Mediators.Core.Modiriat.PersonnelAccessibleUsecase.Models;

namespace Test.Unit.Mediators.Core.Modiriat.PersonnelAccessibleUsecase
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.PersonnelAccessibleUsecase.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        public MediateOutFlowTest()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
        }
        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            var expectedNames = expected.Element("accessibleUseCaseServiceVOList").Elements().Where(x => x.Name == "com.fanap.business.management.valueobjects.SharedSystemOperationVO").ToList();
            var actualAccountOwners = actual.GetJsonPropValue("ResultData.Result").JsonDeserialize<List<ResultDataModel>>();
            for (int i = 0; i < expectedNames.Count(); i++)
            {
                Assert.Equal(expectedNames[i].Element("sequenceCode").Value, actualAccountOwners[i].SequenceCode);
                Assert.Equal(expectedNames[i].Element("name").Value, actualAccountOwners[i].Name);
            }

        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
