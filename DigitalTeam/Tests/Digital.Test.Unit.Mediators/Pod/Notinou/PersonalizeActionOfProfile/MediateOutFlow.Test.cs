using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Builders.ResponseModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.PersonalizeActionOfProfile.Mediator>
    {
        #region PrivateFields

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
                DispatcherMessage.EndPointResponse = _responseModelBuilder.SuccessResponseModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = response;
            DispatcherMessage.StatusCode = HttpStatusCode.OK;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(_responseModelBuilder.SuccessResponseModel, successMessage);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Equal(actual.Message, expectedResult.Message);
        }


        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_UnknownErrorResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnknownErrorCodeModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, _responseModelBuilder.UnknownErrorCodeModel.ErrorDescription);
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnsuccessResponseModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var unSuccessThirdPartyMessage = await RequestManager.GetThirdPartyResultMessages(ConstVariables.PodNotinouSource, _responseModelBuilder.UnsuccessResponseModel.ErrorCode);
            var expectedResult = ResultTest.Create(_responseModelBuilder.UnsuccessResponseModel, unSuccessThirdPartyMessage);

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expectedResult.Message);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessfulWithDuplicateCodesResponse_UnsuccessResult()
        {
            var duplicateErrorCode = _responseModelBuilder.UnsuccessDuplicateCodeResponseModel;
            DispatcherMessage.EndPointResponse = duplicateErrorCode.ToJson();
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = duplicateErrorCode.ErrorCode;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var unSuccessThirdPartyMessage = await RequestManager.GetThirdPartyResultMessages(ConstVariables.PodNotinouSource, duplicateErrorCode.ErrorCode);
            var expectedResult = ResultTest.Create(duplicateErrorCode, unSuccessThirdPartyMessage);

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, duplicateErrorCode.ErrorDescription);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessNullPerPropertyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullPerPropertyResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessNullPerPropertyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessNullPerPropertyResponse_UnsuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullPerPropertyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_NullPerPropertyResponse_NotThrowsException(InputTest inputTest)
        {
            var hasException = false;
            try
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
                SetStaticValues();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception)
            {
                hasException = true;
            }

            Assert.False(hasException);
        }

        #region Private Methods
        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = RandomGenerator.StringMaker.GetNumeric(3);
        }
        #endregion
    }
}
