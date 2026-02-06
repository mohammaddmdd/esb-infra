using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Mediators.Cbi.Sayah.ChangeAccount.Builders.ResponseModels;
using System;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Sayah.ChangeAccount
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Sayah.ChangeAccount.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        private readonly ResponseModelBuilderFailed _responseModelBuilderFailed;

        public MediateOutFlowTest()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
            _responseModelBuilderFailed = new ResponseModelBuilderFailed();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidData;

            if (!string.IsNullOrEmpty(strResponse))              
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
        }

        [Fact]
        public async Task MediateOutFlow_InValidDataParam_UnSuccess()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderFailed.OutFlowInValidDataParam;

            if (!string.IsNullOrEmpty(strResponse))              
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(RsCodeResource.UnknownError, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());

            var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();

            Assert.Equal(errorPath, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList[0].ParamName"));
            Assert.Equal(errorPath, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList[0].ParamPath"));
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList[0].Code").ToInt());

        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowBadResponse), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InValidData_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";            

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            try
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);

                Assert.NotEmpty(DispatcherMessage.EndPointResponse);
                Assert.Equal("application/json", DispatcherMessage.ContentType);
                Assert.Equal(RsCodeResource.UnknownError, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
                Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            }         
        }       
    }
}
