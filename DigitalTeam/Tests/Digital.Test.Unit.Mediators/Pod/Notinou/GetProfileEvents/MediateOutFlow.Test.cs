using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Builders.ResultModelBuilder;
using Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Shared;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Notinou.GetProfileEvents
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.GetProfileEvents.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResultDataModelBuilder _resultDataModelBuilder;

        #endregion

        #region Constructors

        public MediateOutFlow()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _resultDataModelBuilder = new ResultDataModelBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_SuccessfulResponse_SuccessfulResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidSuccessfulModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccess(_responseModelBuilder.ValidSuccessfulModel);

            Assert.Equal(actual.ResultData.Content[0].EventName, expectedResultData.Content[0].EventName);
            Assert.Equal(actual.ResultData.Content[0].InsertTimestamp, expectedResultData.Content[0].InsertTimestamp);
            Assert.Equal(actual.ResultData.Content[0].Description, expectedResultData.Content[0].Description);
            Assert.Equal(actual.ResultData.Content[0].UpdateTimestamp, expectedResultData.Content[0].UpdateTimestamp);
            Assert.Equal(actual.ResultData.Content[0].EventId, expectedResultData.Content[0].EventId);
            Assert.Equal(actual.ResultData.Content[0].ProfileCount, expectedResultData.Content[0].ProfileCount);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].PrimaryIdType, expectedResultData.Content[0].Profiles[0].PrimaryIdType);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].InsertTime, expectedResultData.Content[0].Profiles[0].InsertTime);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].PrimaryId, expectedResultData.Content[0].Profiles[0].PrimaryId);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].SecondaryId, expectedResultData.Content[0].Profiles[0].SecondaryId);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].SecondaryIdType, expectedResultData.Content[0].Profiles[0].SecondaryIdType);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].ConditionStatement[0].ToJson(), expectedResultData.Content[0].Profiles[0].Conditions[0].ConditionStatement[0].ToJson());
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].ConditionStatement[2].ToJson(), expectedResultData.Content[0].Profiles[0].Conditions[0].ConditionStatement[2].ToJson());
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].ConditionId, expectedResultData.Content[0].Profiles[0].Conditions[0].ConditionId);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].OriginId, expectedResultData.Content[0].Profiles[0].Conditions[0].OriginId);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].Priority, expectedResultData.Content[0].Profiles[0].Conditions[0].Priority);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].Active, expectedResultData.Content[0].Profiles[0].Conditions[0].Active);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].Customized, expectedResultData.Content[0].Profiles[0].Conditions[0].Customized);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].Original, expectedResultData.Content[0].Profiles[0].Conditions[0].Original);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].ActionStatement[0].ToJson(), expectedResultData.Content[0].Profiles[0].Conditions[0].ActionStatement[0].ToJson());
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].ActionStatement[2].ToJson(), expectedResultData.Content[0].Profiles[0].Conditions[0].ActionStatement[2].ToJson());
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].TimeRestriction.From, expectedResultData.Content[0].Profiles[0].Conditions[0].TimeRestriction.From);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].TimeRestriction.To, expectedResultData.Content[0].Profiles[0].Conditions[0].TimeRestriction.To);
            Assert.Equal(actual.ResultData.Content[0].Profiles[0].Conditions[0].TimeRestriction.SendTime, expectedResultData.Content[0].Profiles[0].Conditions[0].TimeRestriction.SendTime);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData.Content);
            Assert.Equal(actual.ResultData.TrackerId, _responseModelBuilder.ValidSuccessfulModel.TrackerId);
            Assert.Equal(actual.ResultData.TotalCount, _responseModelBuilder.ValidSuccessfulModel.TotalCount.ToSafeString());
            Assert.Equal(actual.ResultData.Price, _responseModelBuilder.ValidSuccessfulModel.Price.ToSafeStringDecimalFormat());
            Assert.Equal(actual.ResultData.Status, _responseModelBuilder.ValidSuccessfulModel.Status.ToSafeString());
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidFailedModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Null(actual.ResultData.Content);
        }
        [Fact]
        public async Task MediateOutFlow_Successful_NotFound()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidNotFoundModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.RecordNotFoundGeneral.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Null(actual.ResultData.Content);
            Assert.Equal(actual.ResultData.TrackerId, _responseModelBuilder.ValidNotFoundModel.TrackerId);
            Assert.Equal(actual.ResultData.TotalCount, _responseModelBuilder.ValidNotFoundModel.TotalCount.ToSafeString());
            Assert.Equal(actual.ResultData.Price, _responseModelBuilder.ValidNotFoundModel.Price.ToSafeStringDecimalFormat());
            Assert.Equal(actual.ResultData.Status, _responseModelBuilder.ValidNotFoundModel.Status.ToSafeString());
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullResponse_SuccessfulResult1(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = JsonConvert.DeserializeObject<Response>(inputTest.RequestBody);

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.ResultData.TrackerId, string.Empty);
            Assert.Equal(actual.ResultData.TotalCount, string.Empty);
            Assert.Equal(actual.ResultData.Price, string.Empty);
            Assert.Equal(actual.ResultData.Status, expectedResultData.Status.ToSafeString());
        }
        #region
        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[ConstVariables.KeyGetProfileEventsDuplicateCodes] = $",";
        }
        #endregion
    }
}
