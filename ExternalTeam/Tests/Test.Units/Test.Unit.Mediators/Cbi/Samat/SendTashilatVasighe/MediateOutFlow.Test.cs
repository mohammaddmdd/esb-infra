using System;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;
using System.Linq;
using Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using Mediator.Ex.Samat.SendTashilatVasighe.Models;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVasighe.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatVasighe
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Samat.SendTashilatVasighe.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        private readonly ResponseModelBuilderFailed _responseModelBuilderFailed;

        public MediateOutFlow()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
            _responseModelBuilderFailed = new ResponseModelBuilderFailed();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidListData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidListData.RequestBody;
            else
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


        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InValidData_UnSuccess(InputTest inputTest)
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

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.False(actual.IsSuccess);

            if (inputTest.ErrorLists != null)
            {
                for (int i = 0; i < inputTest.ErrorLists.Count; i++)
                {
                    var actualError = actual.ErrorList[i];
                    var expectedError = inputTest.ErrorLists[i];

                    Assert.Equal(expectedError.Code, actualError.Code);
                    Assert.Equal(expectedError.ParamName, actualError.ParamName);
                    Assert.Equal(expectedError.ParamPath, actualError.ParamPath);
                }
            }

        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowBadData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_BadData_ThrowsException(InputTest inputTest)
        {
            try
            {
                var strResponse = @"";
                string requestBody;

                if (string.IsNullOrEmpty(strResponse))
                    requestBody = inputTest.RequestBody;
                else
                    requestBody = strResponse;

                DispatcherMessage.EndPointResponse = requestBody;

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
    }
}
