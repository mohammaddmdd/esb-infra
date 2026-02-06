using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.GetShebaInfo.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.GetShebaInfo.Builders.ResultModelBuilders;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Mediator.Dgt.PodDgt.GetShebaInfo.Models;
using Mediator.Dgt.PodDgt.GetShebaInfo.Shared;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.GetShebaInfo
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodDgt.GetShebaInfo.Mediator>
    {
        private List<string> _successfullErrorCodes = new List<string>();
        private ResultModelBuilder _resultModelBuilder;
        public MediateOutFlow()
        {
            _resultModelBuilder = new ResultModelBuilder();
            _successfullErrorCodes.Add("226");

        }



        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult_WithInpuString()
        {
            var strResponse = @"";
            var createdReponse = BaseResponseModelBuilder.ValidModelAccountActive;
            if (string.IsNullOrEmpty(strResponse))
            {
                DispatcherMessage.EndPointResponse = createdReponse.ToJson();
            }

            else
                DispatcherMessage.EndPointResponse = strResponse;

            SetMediatoDependentValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.CreateSuccess(createdReponse, _successfullErrorCodes);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(actual.RsCode, RsCodeResource.SuccessResult.ToSafeInt());
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Result);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult_AccountBlocked()
        {
            var createdReponse = BaseResponseModelBuilder.ValidModelAccountBlocked;
            DispatcherMessage.EndPointResponse = createdReponse.ToJson();
            SetMediatoDependentValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.CreateSuccess(createdReponse, _successfullErrorCodes);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);

            Assert.Equal(actual.RsCode, RsCodeResource.SuccessResult.ToSafeInt());
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Result);

        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult_AccountWithDrawBlocked()
        {

            var createdReponse = BaseResponseModelBuilder.ValidModelAccountWithDrawBlocked;
            DispatcherMessage.EndPointResponse = createdReponse.ToJson();
            SetMediatoDependentValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.CreateSuccess(createdReponse, _successfullErrorCodes);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);

            Assert.Equal(actual.RsCode, RsCodeResource.SuccessResult.ToSafeInt());
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Result);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult_AccountActive()
        {

            var createdReponse = BaseResponseModelBuilder.ValidModelAccountActive;
            DispatcherMessage.EndPointResponse = createdReponse.ToJson();
            SetMediatoDependentValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.CreateSuccess(createdReponse, _successfullErrorCodes);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);

            Assert.Equal(actual.RsCode, RsCodeResource.SuccessResult.ToSafeInt());
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Result); ;
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult_OtherTYpe()
        {

            var createdReponse = BaseResponseModelBuilder.ValidModelOtherType;
            DispatcherMessage.EndPointResponse = createdReponse.ToJson();
            SetMediatoDependentValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.CreateSuccess(createdReponse, _successfullErrorCodes);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);

            Assert.Equal(actual.RsCode, RsCodeResource.SuccessResult.ToSafeInt());
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Result);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessModelNoSheba), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult_NoSheba(InputTest inputTest)
        {

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetMediatoDependentValues();
            DispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{DispatcherMessage.GetMediatorName()}", new InputRequest() { Sheba = "IR123456" }.ToJson());

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);


            Assert.True(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.NotNull(actual.ResultData);
        }


        private void SetMediatoDependentValues()
        {
            DispatcherMessage.StaticValues[ConstVariables.ErrorCodesMakeShebaResponseTrue] = "226";
            DispatcherMessage.StaticValues[ConstVariables.ErrorCodesOfShebaNotFound] = "226";
        }
    }
}