using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.GetMyStartableDesigns.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.ModernBanking.GetMyStartableDesigns.Shared;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetMyStartableDesigns
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.ModernBanking.GetMyStartableDesigns.Mediator>
    {

        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;

        public MediateOutFlowTest()
        {

            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var inputTest = _responseModelBuilderSuccess.OutFlowValidData;
            var testResponse = @"";
            if (string.IsNullOrEmpty(testResponse))
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            }
            else
            {
                DispatcherMessage.EndPointResponse = testResponse;
            }

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            var expectedDesign = inputTest.RequestBody.ToJobject();
            Assert.Equal(expectedDesign.GetJsonPropValue("designs.pageSize"), actual.GetJsonPropValue($"ResultData.PageSize"));
            Assert.Equal(expectedDesign.GetJsonPropValue("designs.pageNumber"), actual.GetJsonPropValue($"ResultData.PageNumber"));
            Assert.Equal(expectedDesign.GetJsonPropValue("designs.total"), actual.GetJsonPropValue($"ResultData.Total"));

            for (int i = 0; i < expectedDesign.GetJsonPropValue("designs.results").ToJArray().Count; i++)
            {
                var expected = inputTest.RequestBody.ToJobject().GetJsonPropValue("designs.results").ToJArray()[i].ToJson().ToJobject();
                Assert.Equal(expected.GetJsonPropValue("definitionId"), actual.GetJsonPropValue($"ResultData.Result[{i}].DefinitionId"));
                Assert.Equal(expected.GetJsonPropValue("title"), actual.GetJsonPropValue($"ResultData.Result[{i}].Title"));
                Assert.Equal(expected.GetJsonPropValue("firstStateName"), actual.GetJsonPropValue($"ResultData.Result[{i}].FirstStateName"));
                Assert.Equal(expected.GetJsonPropValue("data.depositNumber"), actual.GetJsonPropValue($"ResultData.Result[{i}].Data.DepositNumber"));
                Assert.Equal(expected.GetJsonPropValue("designer"), actual.GetJsonPropValue($"ResultData.Result[{i}].Designer"));
                Assert.Equal(expected.GetJsonPropValue("id"), actual.GetJsonPropValue($"ResultData.Result[{i}].Id"));
                Assert.Equal(expected.GetJsonPropValue("isEnable"), actual.GetJsonPropValue($"ResultData.Result[{i}].IsEnable"));

                if (expected.GetJsonPropValue("userStates") != null)
                {
                    for (int j = 0; j < expected.GetJsonPropValue("userStates").ToJArray().Count; j++)
                    {
                        var expectedUserStates = expected.GetJsonPropValue("userStates").ToJArray()[j].ToJson().ToJobject();

                        Assert.Equal(expectedUserStates.GetJsonPropValue("name"), actual.GetJsonPropValue($"ResultData.Result[{i}].UserStates[{j}].Name"));
                        Assert.Equal(expectedUserStates.GetJsonPropValue("location.x"), actual.GetJsonPropValue($"ResultData.Result[{i}].UserStates[{j}].Location.X"));
                        Assert.Equal(expectedUserStates.GetJsonPropValue("location.y"), actual.GetJsonPropValue($"ResultData.Result[{i}].UserStates[{j}].Location.Y"));
                        Assert.Equal(expectedUserStates.GetJsonPropValue("assignees"), actual.GetJsonPropValue($"ResultData.Result[{i}].UserStates[{j}].Assignees"));

                    }
                }

                if (expected.GetJsonPropValue("endSuccessStates") != null)
                {
                    for (int j = 0; j < expected.GetJsonPropValue("endSuccessStates").ToJArray().Count; j++)
                    {
                        var expectedendSuccessStates = expected.GetJsonPropValue("endSuccessStates").ToJArray()[j].ToJson().ToJobject();

                        Assert.Equal(expectedendSuccessStates.GetJsonPropValue("name"), actual.GetJsonPropValue($"ResultData.Result[{i}].EndSuccessStates[{j}].Name"));
                        Assert.Equal(expectedendSuccessStates.GetJsonPropValue("location.x"), actual.GetJsonPropValue($"ResultData.Result[{i}].EndSuccessStates[{j}].Location.X"));
                        Assert.Equal(expectedendSuccessStates.GetJsonPropValue("location.y"), actual.GetJsonPropValue($"ResultData.Result[{i}].EndSuccessStates[{j}].Location.Y"));

                    }
                }

                if (expected.GetJsonPropValue("endFailedStates") != null)
                {
                    for (int j = 0; j < expected.GetJsonPropValue("endFailedStates").ToJArray().Count; j++)
                    {
                        var expectedEndFailedStates = expected.GetJsonPropValue("endFailedStates").ToJArray()[j].ToJson().ToJobject();

                        Assert.Equal(expectedEndFailedStates.GetJsonPropValue("name"), actual.GetJsonPropValue($"ResultData.Result[{i}].EndFailedStates[{j}].Name"));
                        Assert.Equal(expectedEndFailedStates.GetJsonPropValue("location.x"), actual.GetJsonPropValue($"ResultData.Result[{i}].EndFailedStates[{j}].Location.X"));
                        Assert.Equal(expectedEndFailedStates.GetJsonPropValue("location.y"), actual.GetJsonPropValue($"ResultData.Result[{i}].EndFailedStates[{j}].Location.Y"));

                    }
                }

                if (expected.GetJsonPropValue("userTransitions") != null)
                {
                    for (int j = 0; j < expected.GetJsonPropValue("userTransitions").ToJArray().Count; j++)
                    {
                        var expectedUserTransitions = expected.GetJsonPropValue("userTransitions").ToJArray()[j].ToJson().ToJobject();

                        Assert.Equal(expectedUserTransitions.GetJsonPropValue("name"), actual.GetJsonPropValue($"ResultData.Result[{i}].UserTransitions[{j}].Name"));
                        Assert.Equal(expectedUserTransitions.GetJsonPropValue("sourceStateName"), actual.GetJsonPropValue($"ResultData.Result[{i}].UserTransitions[{j}].SourceStateName"));
                        Assert.Equal(expectedUserTransitions.GetJsonPropValue("destinationStateName"), actual.GetJsonPropValue($"ResultData.Result[{i}].UserTransitions[{j}].DestinationStateName"));
                        Assert.Equal(expectedUserTransitions.GetJsonPropValue("submitButtonText"), actual.GetJsonPropValue($"ResultData.Result[{i}].UserTransitions[{j}].SubmitButtonText"));
                        Assert.Equal(expectedUserTransitions.GetJsonPropValue("submitButtonType"), actual.GetJsonPropValue($"ResultData.Result[{i}].UserTransitions[{j}].SubmitButtonType"));
                        Assert.Equal(expectedUserTransitions.GetJsonPropValue("submitButtonText"), actual.GetJsonPropValue($"ResultData.Result[{i}].UserTransitions[{j}].SubmitButtonText"));

                        Assert.Equal(expectedUserTransitions.GetJsonPropValue("points.x"), actual.GetJsonPropValue($"ResultData.Result[{i}].UserTransitions[{j}].Points.X"));
                        Assert.Equal(expectedUserTransitions.GetJsonPropValue("points.y"), actual.GetJsonPropValue($"ResultData.Result[{i}].UserTransitions[{j}].Points.Y"));

                    }
                }
            }
        }


        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInternalServerError), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_RsCode0(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
            await CommonExceptionActions(inputTest);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInvalidToken), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidToken_RsCode1865(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;
            await CommonExceptionActions(inputTest);
        }


        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowBadRequest), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidValueFormat_RsCode1650(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            await CommonExceptionActions(inputTest);
        }

        #region Private methods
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
