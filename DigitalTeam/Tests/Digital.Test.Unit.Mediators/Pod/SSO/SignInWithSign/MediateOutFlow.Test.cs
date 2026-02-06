using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.SSO.SignInWithSign.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.SSO.SignInWithSign.Builders.ResultModelBuilder;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.SSO.SignInWithSign.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.SignInWithSign
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.Pod.SSO.SignInWithSign.Mediator>
    {
        #region Fields

        private readonly ResultDataModelBuilder _resultDataModelBuilder;
        private readonly ResponseModelBuilder _responseModelBuilder;

        #endregion

        #region Constructor

        public MediateOutFlow()
        {
            _resultDataModelBuilder = new ResultDataModelBuilder();
            _responseModelBuilder = new ResponseModelBuilder();
        }

        #endregion

        #region Private Methods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues["SignInWithSignDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
        }

        #endregion

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedStatusCode), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidFailedModel.ToJson();

            if (int.TryParse(inputTest.RequestBody, out int statusCode))
                DispatcherMessage.StatusCode = (HttpStatusCode)statusCode;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrWhiteSpace(response))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = response;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(successMessage, _responseModelBuilder.ValidModel);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }
    }
}