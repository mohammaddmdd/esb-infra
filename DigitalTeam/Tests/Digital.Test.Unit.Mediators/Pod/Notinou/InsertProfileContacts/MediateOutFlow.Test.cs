using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Threading.Tasks;
using Xunit;
using Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Builders.ResponseModelBuilders;
using Newtonsoft.Json;
using Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Models;
using FluentAssertions;
using System.Net;
using Digital.Test.Unit.Shared.Helpers;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.InsertProfileContacts.Mediator>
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
            var expectedResult = ResultTest.Create(successMessage, BaseResponseModelBuilder.ValidModel);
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
            var expectedResult = ResultTest.Create(successMessage, BaseResponseModelBuilder.ValidBaseNullModel);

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
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultDataTest>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, _responseModelBuilder.FailedModel.ErrorDescription);
        }

        [Fact]
        public async Task MediateOutFlow_Response_UnSuccessDuplicatedResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.DuplicatedModel.ToJson();
            DispatcherMessage.StaticValues["InsertProfileContactsDuplicateCodes"] = _responseModelBuilder.DuplicatedModel.ErrorCode;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultDataTest>>(DispatcherMessage.EndPointResponse);
            var unSuccessThirdPartyMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SSOClientNotCreated.ToSafeInt());
            var expectedResult = ResultTest.Create(unSuccessThirdPartyMessage, _responseModelBuilder.DuplicatedModel);

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, _responseModelBuilder.DuplicatedModel.ErrorDescription);
        }

        #region Private Methods
        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues["InsertProfileContactsDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
        }
        #endregion
    }
}
