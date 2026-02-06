using FluentAssertions;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Builders.ResponseModelBuilders;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Models;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService
{
    public class MediateOutFlow : MediatorInitializer<Mediator.In.Core.CompleteIlcCreditService.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_UnsuccessGeneralVOResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessGeneralVOModel;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var unsuccessGeneralVOResponse = await ResponseModelBuilder.UnsuccessGeneralVOModel.XmlDeserialize<GeneralVOTest>();
            var message = await RequestManager.GetThirdPartyResultMessages(ConstVariables.SourceName, unsuccessGeneralVOResponse.rsCode);
            var expected = ResultTest.Create(message, null);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(actual.RsCode, expected.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.Message, expected.Message);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessCompleteIlcCreditVONullesponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessNullCompleteIlcCreditVOModel;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetThirdPartyResultMessages(ConstVariables.SourceName, null);
            var expected = ResultTest.Create(message, null);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(actual.RsCode, expected.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.Message, expected.Message);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessCompleteIlcCreditVOResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessCompleteIlcCreditVOModel;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var unsuccessResponse = await ResponseModelBuilder.UnsuccessCompleteIlcCreditVOModel.XmlDeserialize<ResponseTest>();
            var message = await RequestManager.GetThirdPartyResultMessages(ConstVariables.SourceName, unsuccessResponse.CompleteIlcCreditVO.RsCode);
            var expected = ResultTest.Create(message, null);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(actual.RsCode, expected.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.Message, expected.Message);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessDuplicateCodeResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessDuplicateCodeModel;
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = ConstVariables.DuplicateCodeRsCode;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetThirdPartyResultMessages(ConstVariables.SourceName, ConstVariables.DuplicateCodeRsCode);
            var expected = ResultTest.Create(message, null);

            Assert.Equal(actual.RsCode, expected.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, ConstVariables.DuplicateMessage);
        }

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
            var successResponse = await BaseResponseModelBuilder.SuccessModel.XmlDeserialize<ResponseTest>();
            var message = await RequestManager.GetThirdPartyResultMessages(ConstVariables.SourceName, successResponse.CompleteIlcCreditVO.RsCode);
            var expected = ResultTest.Create(message, successResponse);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successResponse = await inputTest.RequestBody.XmlDeserialize<ResponseTest>();
            var message = await RequestManager.GetThirdPartyResultMessages(ConstVariables.SourceName, successResponse.CompleteIlcCreditVO.RsCode);
            var expected = ResultTest.Create(message, successResponse);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponseWithOtherValues_SuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.SuccessGeneralVOWithOtherValuesModel;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successResponse = await ResponseModelBuilder.SuccessGeneralVOWithOtherValuesModel.XmlDeserialize<GeneralVOTest>();
            var message = await RequestManager.GetThirdPartyResultMessages(ConstVariables.SourceName, successResponse.rsCode);
            var expected = ResultTest.Create(message, null);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
        }

        #region PrivateMethods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = RandomGenerator.StringMaker.GetNumeric(3);
        }

        #endregion
    }
}