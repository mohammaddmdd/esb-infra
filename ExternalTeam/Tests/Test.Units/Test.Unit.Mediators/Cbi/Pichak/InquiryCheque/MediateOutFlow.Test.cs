using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Newtonsoft.Json;
using Test.Unit.Shared.Resources;
using Mediator.Pichak.InquiryCheque.Models;
using Test.Unit.Mediators.Cbi.Pichak.InquiryCheque.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Mediators.Cbi.Pichak.InquiryCheque.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Pichak.InquiryCheque
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Pichak.InquiryCheque.Mediator>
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

            var actual = JsonConvert.DeserializeObject<FailedResult>(DispatcherMessage.EndPointResponse);

            var rootMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.CustomerAccountHolderHasReturnedCheque.ToSafeInt());
            var expectedResultData = FailedResultTest.CreateFailed(rootMessage, _responseHeaderAndStatusBuilder.RequestTraceId);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            Assert.True(result.Count == 0);
        }

        [Fact]
        public async Task MediateOutFlow_PichackFailedValidationResponseModel_InvalidSubmittedData()
        {
            _responseHeaderAndStatusBuilder.BuildPichakFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildPichackFailedValidationResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<FailedResult>(DispatcherMessage.EndPointResponse);

            var rootMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt());
            var errorMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.WrongInputParameters.ToSafeInt());
            var expectedResultData = FailedResultTest.CreateFailed(rootMessage, errorMessage, _responseModelBuilder.BuildPichackFailedValidationResponse(), _responseHeaderAndStatusBuilder.RequestTraceId);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            Assert.True(result.Count == 0);
        }
    }
}
