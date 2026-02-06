using FluentAssertions;
using Newtonsoft.Json;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport.Models;
using Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport
{
    public class MediateOutFlow : MediatorInitializer<Mediator.In.Core.FileOperationErrorReport.Mediator>
    {
        #region Private Methods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = RandomGenerator.StringMaker.GetNumeric(3);
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.SuccessModel;
            else
                DispatcherMessage.EndPointResponse = response;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var deserializeResponse = await BaseResponseModelBuilder.SuccessModel.XmlDeserialize<ResponseTest>();
            var expected = ResultTest.Create(successMessage, deserializeResponse);

            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.Equal(expected.Message, actual.Message);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }
        [Fact]
        public async Task MediateOutFlow_UnsuccessGeneralVoResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessWrongUsernameOrPasswordModel;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.WrongUsernameOrPassword.ToSafeInt());
            var expected = ResultTest.Create(message, null);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(actual.RsCode, expected.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.Message, expected.Message);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.ValidUnsuccessResponseModel;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.InvalidDateFormat.ToSafeInt());
            var expected = ResultTest.Create(message, null);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Null(actual.ResultData); 
            Assert.Equal(actual.Message, expected.Message);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessUnknownErrorResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.ValidUnsuccessUnknownErrorModel;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.UnknownError.ToSafeInt());
            var expected = ResultTest.Create(message, null);

            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Null(actual.ResultData);
            Assert.Equal(actual.Message, ResponseModelBuilder.ValidUnsuccessUnknownErrorModel.LoadXml().Elements("errorMessage").First().Value);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessDuplicateCodeResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessDuplicateCodeModel;
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = CoreRsCodes.DuplicateCode;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, RsCodeResource.InvalidDateFormat.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.Message, ConstVariables.DuplicateMessage);
            Assert.Null(actual.ErrorList);
        }
        
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_ValidNullObjectResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var deserializeResponse = await inputTest.RequestBody.XmlDeserialize<ResponseTest>();
            var expected = ResultTest.Create(successMessage, deserializeResponse);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.OtherValuesNullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponseWithOtherValues_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var deserializeResponse = await inputTest.RequestBody.XmlDeserialize<ResponseTest>();
            var expected = ResultTest.Create(successMessage, deserializeResponse);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }
    }
}
