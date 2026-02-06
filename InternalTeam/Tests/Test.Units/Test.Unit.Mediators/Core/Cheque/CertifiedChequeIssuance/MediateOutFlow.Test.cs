using FluentAssertions;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Cheque.CertifiedChequeIssuance.Builders.ResponseModelBuilders;
using Test.Unit.Mediators.Core.Cheque.CertifiedChequeIssuance.Models;
using Test.Unit.Mediators.Core.Cheque.CertifiedChequeIssuance.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.CertifiedChequeIssuance
{
    public class MediateOutFlow : MediatorInitializer<Mediator.In.Core.CertifiedChequeIssuance.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_UnsuccessResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessCoreExceptionModel;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.Core_Exception.ToSafeInt());
            var expected = ResultTest.Create(message);

            Assert.Equal(actual.RsCode, expected.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.Message, expected.Message);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessDuplicateCodeResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessDuplicateCodeModel;
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = ConstVariables.DuplicateCode;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(ConstVariables.DuplicateCode.ToSafeInt());
            var expected = ResultTest.Create(message);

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
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expected = ResultTest.Create(successMessage);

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
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expected = ResultTest.Create(successMessage);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponseWithOtherValues_SuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.ValidWithOtherValuesModel;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expected = ResultTest.Create(message);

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