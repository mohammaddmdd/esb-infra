using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Builders.ResponseModels;
using Newtonsoft.Json;
using Test.Unit.Shared.Resources;
using Mediator.Pichak.TransferCheque.Models;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models.ResultModels;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.Cbi.Pichak.TransferCheque
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Pichak.TransferCheque.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResponseHeaderAndStatusBuilder _responseHeaderAndStatusBuilder;

        #endregion

        #region Constructors

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _responseHeaderAndStatusBuilder = new ResponseHeaderAndStatusBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_PichakSuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            _responseHeaderAndStatusBuilder.BuildPichakSuccessResponseHeaderAndStatus(DispatcherMessage);

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            var expectedResultData = ResultTest.CreateSuccess(successMessage, _responseModelBuilder.ValidModel, _responseHeaderAndStatusBuilder.RequestTraceId);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            Assert.True(result.Count == 0);
        }

        [Fact]
        public async Task MediateOutFlow_PichackFailedResponseModel_HasReturnedCheque()
        {
            _responseHeaderAndStatusBuilder.BuildPichakFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildPichackFailedResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);           

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            var rootMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.CustomerAccountHolderHasReturnedCheque.ToSafeInt());
            var expectedResultData = ResultTest.CreateFailed(rootMessage, _responseHeaderAndStatusBuilder.RequestTraceId);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            Assert.True(result.Count == 0);
        }

        [Fact]
        public async Task MediateOutFlow_PichackFailedValidationResponseModel_InvalidSubmittedData()
        {
            _responseHeaderAndStatusBuilder.BuildPichakFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildPichackFailedValidationResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            var rootMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt());
            var errorMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.WrongInputParameters.ToSafeInt());
            var expectedResultData = ResultTest.CreateFailed(rootMessage, errorMessage, _responseModelBuilder.BuildPichackFailedValidationResponse(), _responseHeaderAndStatusBuilder.RequestTraceId);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            Assert.True(result.Count == 0);
        }
    }
}
