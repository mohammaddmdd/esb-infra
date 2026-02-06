using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;
using System.Linq;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Builders.ResponseModelBuilder;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Shared.Resources;
using System;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Samat.SendTashilatNewAsli.Mediator>
    {

        [Fact]
        public async Task MediateOutFlow_NullResponse_FailedResult()
        {
            try
            {
                string strResponse = null;
                DispatcherMessage.EndPointResponse = strResponse;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedTheory), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponse_FailedResult(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.Equal((expected.GetXmlPropValue("HasError").ToBool() && !expected.GetXmlPropValue("ReturnValue").ToBool())
               , !string.IsNullOrWhiteSpace(actual.GetJsonPropValue("ErrorList")));
            Assert.Equal((expected.GetXmlPropValue("HasError").ToBool() && expected.GetXmlPropValue("ReturnValue").ToBool()), actual.GetJsonPropValue("IsSuccess").ToBool());

            var errorList = actual.GetJsonPropValue("ErrorList[0]").ToJobject();
            var responseErrorCode = expected.GetXmlPropValue("ErrorCd");
            var esbErrorMessage = await RequestManager.GetThirdPartyResultMessages("Samat", responseErrorCode);
            Assert.Equal(esbErrorMessage.RsCode.ToString(), errorList.GetJsonPropValue("Code"));
            Assert.Equal(esbErrorMessage.FaMessage.ToString(), errorList.GetJsonPropValue("Desc"));
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessTheory), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfullResponse_SuccessfulResult(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal((!expected.GetXmlPropValue("HasError").ToBool() && expected.GetXmlPropValue("ReturnValue").ToBool())
                , string.IsNullOrWhiteSpace(actual.GetJsonPropValue("ErrorList")));
            Assert.Equal((!expected.GetXmlPropValue("HasError").ToBool() && expected.GetXmlPropValue("ReturnValue").ToBool()), actual.GetJsonPropValue("IsSuccess").ToBool());
        }

    }
}
