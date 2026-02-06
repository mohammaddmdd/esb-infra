using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Threading.Tasks;
using Xunit;
using System.Net;
using Newtonsoft.Json;
using FluentAssertions;
using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Builders.ResponseModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models;
using Digital.Test.Unit.Shared.Helpers;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Builders.RequestModelBuilders
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.AddUserProfileBulk.Mediator>
    {
        #region Fields

        private readonly ResponseModelBuilder _responseModelBuilder;

        #endregion

        #region Constructor

        public MediateOutFlow()
        {
            _responseModelBuilder = new ResponseModelBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = response;
            DispatcherMessage.StatusCode = HttpStatusCode.OK;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(BaseResponseModelBuilder.ValidModel, successMessage);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Equal(actual.Message, expectedResult.Message);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessNullResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidBaseNullModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = response;
            DispatcherMessage.StatusCode = HttpStatusCode.OK;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultDataTest>>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(BaseResponseModelBuilder.ValidBaseNullModel, successMessage);

            actual.Should().BeEquivalentTo(expectedResult);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Equal(actual.Message, expectedResult.Message);
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.FailedModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, _responseModelBuilder.FailedModel.ErrorDescription);
        }

        [Fact]
        public async Task MediateOutFlow_Response_UnSuccessDuplicatedResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.DuplicatedModel.ToJson();
            DispatcherMessage.StaticValues["AddUserProfileBulkDuplicateCodes"] = _responseModelBuilder.DuplicatedModel.ErrorCode;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var unSuccessThirdPartyMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SSOClientNotCreated.ToSafeInt());
            var expectedResult = ResultTest.Create(BaseResponseModelBuilder.ValidModel, unSuccessThirdPartyMessage);

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, _responseModelBuilder.DuplicatedModel.ErrorDescription);
        }


        [Fact]
        public async Task MediateOutFlow_UnSuccessFulNullResponseNullErrorCode_UnSuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.FullNullModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var unSuccessThirdPartyMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.UnknownError.ToSafeInt());
            var expectedResult = ResultTest.Create(_responseModelBuilder.FullNullModel, unSuccessThirdPartyMessage);

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expectedResult.Message);
        }

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues["AddUserProfileBulkDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
        }
    }
}
