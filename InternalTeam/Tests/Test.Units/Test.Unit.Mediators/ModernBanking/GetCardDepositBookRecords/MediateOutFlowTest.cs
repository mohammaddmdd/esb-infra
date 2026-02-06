using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Models;
using Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Shared;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.ModernBanking.GetCardDepositBookRecords.Mediator>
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
            {
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.JsonDeserialize<ResponseModelTest[]>();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            var actualResultData = actual.GetJsonPropValue("ResultData.Result").JsonDeserialize<ResponseModelTest[]>();

            for (var i = 0; i < actualResultData.Count(); i++)
            {
                Assert.Equal(actualResultData[i].Id, expected[i].Id);
                Assert.Equal(actualResultData[i].DataName, expected[i].DataName);
                Assert.Equal(actualResultData[i].DataNumber, expected[i].DataNumber);
                Assert.Equal(actualResultData[i].IsDefault, expected[i].IsDefault);
                Assert.Equal(actualResultData[i].IsFavorite, expected[i].IsFavorite);
                Assert.Equal(actualResultData[i].IsSource, expected[i].IsSource);
                Assert.Equal(actualResultData[i].MbSubSystem, expected[i].MbSubSystem);
                Assert.Equal(actualResultData[i].Type, expected[i].Type);
            }
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_MethodNotAllowed_RsCode405(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.MethodNotAllowed;
            await CommonExceptionActions(inputTest);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowEmptyList), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_EmptyList_RsCode1122(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;  
        }


        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowBadRequest), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_BadRequest_RsCode1650(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            await CommonExceptionActions(inputTest);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInvalidToken), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidToken_RsCode1865(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.Unauthorized;
            await CommonExceptionActions(inputTest);
        }

        #region  Private Methods
        private async Task CommonExceptionActions(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
            {
                requestBody = inputTest.RequestBody;
            }
            else
            {
                requestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
        #endregion
    }
}