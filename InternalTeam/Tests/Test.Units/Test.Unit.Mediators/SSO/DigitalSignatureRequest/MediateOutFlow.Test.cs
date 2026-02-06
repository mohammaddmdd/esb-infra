using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Mediators.SSO.DigitalSignatureRequest.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.SSO.DigitalSignatureRequest.Shared;

namespace Test.Unit.Mediators.SSO.DigitalSignatureRequest
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.SSO.DigitalSignatureRequest.Mediator>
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
            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(Consts.ContentType , DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.GetJsonPropValue("UserIdentifier").GetJsonStrPropValue("owner"), actual.GetJsonPropValue("ResultData.UserIdentifier.Owner"));
            Assert.Equal(expected.GetJsonPropValue("UserIdentifier").GetJsonStrPropValue("holder"), actual.GetJsonPropValue("ResultData.UserIdentifier.Holder"));
            Assert.Equal(expected.GetJsonPropValue("UserIdentifier").GetJsonStrPropValue("certificateProfileTypeId"), actual.GetJsonPropValue("ResultData.UserIdentifier.CertificateProfileTypeId"));
            Assert.Equal(expected.GetJsonPropValue("UserIdentifier").GetJsonStrPropValue("certificateAlias"), actual.GetJsonPropValue("ResultData.UserIdentifier.CertificateAlias"));
            Assert.Equal(expected.GetJsonPropValue("MSSP_TransID"), actual.GetJsonPropValue("ResultData.MsspTransId"));
            Assert.Equal(expected.GetJsonPropValue("Status").GetJsonStrPropValue("StatusCode").GetJsonStrPropValue("Value"), actual.GetJsonPropValue("ResultData.Status.StatusCode.Value"));
            Assert.Equal(expected.GetJsonPropValue("Signature"), actual.GetJsonPropValue("ResultData.Signature"));
            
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
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
