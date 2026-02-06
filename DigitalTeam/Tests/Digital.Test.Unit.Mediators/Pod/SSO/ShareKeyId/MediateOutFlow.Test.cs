using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Builders.ResultModelBuilder;
using Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Mediator.Dgt.Pod.SSO.ShareKeyId.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.Pod.SSO.ShareKeyId.Mediator>
    {
        #region Private Fields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResultDataModelBuilder _resultDataModelBuilder;

        #endregion

        #region Constructor

        public MediateOutFlow()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _resultDataModelBuilder = new ResultDataModelBuilder();
        }

        #endregion

        #region Private Methods

        private void SetStaticValuesAndApiConfigs()
        {
            DispatcherMessage.ApiOptions[ConstVariables.ValueAcceptLanguage] = ConstVariables.FaLanguage;
            DispatcherMessage.StaticValues[ConstVariables.KeyShareKeyIdDuplicateCodes] = RandomGenerator.StringMaker.GetNumeric(3);
            DispatcherMessage.ApiOptions[ConstVariables.ApiConfigDiffLockExpiary] = RandomGenerator.StringMaker.GetNumeric(13);
            DispatcherMessage.SetExtraValue(ConstVariables.SetDataInCache, false);
            DispatcherMessage.SetExtraValue(ConstVariables.PodRedisKeyShare, RandomGenerator.StringMaker.GetNumeric(10));
            DispatcherMessage.SetExtraValue(ConstVariables.PodRedisShareKeyLockKey, RandomGenerator.StringMaker.GetNumeric(10));
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_SuccessfulResponse_SuccessfulResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            SetStaticValuesAndApiConfigs();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(successMessage, _responseModelBuilder.ValidModel, successMessage.FaMessage);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedStatusCode), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidFailedModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            if (int.TryParse(inputTest.RequestBody, out int statusCode))
                DispatcherMessage.StatusCode = (HttpStatusCode)statusCode;

            SetStaticValuesAndApiConfigs();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateUnSuccessful(_responseModelBuilder.ValidFailedModel);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulNullResponse_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValuesAndApiConfigs();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }
    }
}
