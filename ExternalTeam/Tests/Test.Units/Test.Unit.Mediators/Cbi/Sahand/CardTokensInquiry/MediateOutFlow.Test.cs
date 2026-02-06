using Xunit;
using System;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Sahand.CardTokensInquiry.Models;
using Mediator.Ex.Sahand.CardTokensInquiry.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Sahand.CardTokensInquiry.Models.SubModels;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models.SubModels;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Sahand.CardTokensInquiry.Mediator>
    {
        private readonly BaseResponseModelBuilder _baseResponseModelBuilder;

        #region Constructors

        public MediateOutFlowTest()
        {
            _baseResponseModelBuilder = new BaseResponseModelBuilder();
        }

        #endregion         

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _baseResponseModelBuilder.ValidModel.ToSafeJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<SuccessResultData>>(DispatcherMessage.EndPointResponse);            
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            var expectedResult = ResultTest.CreateSuccess(successMessage, _baseResponseModelBuilder.ValidModel).ToSafeJson();            
            var expected = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<SuccessResultDataTest>>(expectedResult);
            
            var response = ObjectComparer.Compare(actual, expected);
            Assert.True(response.Count == 0);

            Assert.Equal(SahandConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);            
        }

        [Fact]
        public async Task MediateOutFlow_InValidResponse_UnSuccess()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _baseResponseModelBuilder.InValidModel.ToSafeJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            DispatcherMessage.SetExtraValue(SahandConst.Trace, RandomGenerator.StringMaker.Get());
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
           
            var trace = DispatcherMessage.GetExtraValue<string>(SahandConst.Trace);                        
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var unSuccessResponse = JsonConvert.DeserializeObject<UnSuccessResponseTest>(_baseResponseModelBuilder.InValidModel.ToSafeJson());
            var endPointResponse = await GenerateEndPointResponse(unSuccessResponse, RequestManager, trace);
            var expected = JsonConvert.DeserializeObject<ResultTest>(endPointResponse);
            
            var response = ObjectComparer.Compare(actual, expected);
            Assert.True(response.Count == 0);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(SahandConst.JsonContentType, DispatcherMessage.ContentType);           
        }

        #region Private Methods

        private async Task<string> GenerateEndPointResponse(ResponseTest response, IRequestManager requestManager, string trace)
        {
            var endPointResponse = string.Empty;
            List<ErrorItem> errorItems = null;
            Message message;
            switch (response)
            {
                case SuccessResponseTest successResponse:
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    endPointResponse = ResultTest.CreateSuccess(message, successResponse).ToSafeJson();
                    break;
                case UnSuccessResponseTest failedResponse:
                    switch (failedResponse.Status)
                    {
                        case (int)SahandStatusType.BusinessException:
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);
                                errorItems = (await Task.WhenAll(failedResponse.Result.Select(e => ConvertToErrorItem(requestManager, ExtractInputProperties(), e)))).ToList();
                                endPointResponse = ResultTest.CreateUnsuccess(message, trace, errorItems).ToSafeJson();
                                break;
                            }
                        case (int)SahandStatusType.AuthenticationException:
                        case (int)SahandStatusType.AuthorizationException:
                        case (int)SahandStatusType.Timeout:
                        case (int)SahandStatusType.InternalServerError:
                        default:
                            message = await requestManager.GetThirdPartyResultMessages(SahandConst.SourceName, failedResponse.Result[0].Code);
                            endPointResponse = ResultTest.CreateUnsuccess(message, trace, errorItems).ToSafeJson();
                            break;
                    }
                    break;
                default:
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);
                        endPointResponse = ResultTest.CreateUnsuccess(message, trace, errorItems).ToSafeJson();
                    }
                    break;
            }
            return endPointResponse;
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "trace" , "Trace" },
                        { "iranianPaymentAccountReference" , "IranianPAR" },
                     };
        }

        private async Task<ErrorItem> ConvertToErrorItem(IRequestManager requestManager, Dictionary<string, string> props, FailedResponseResultTest error)
        {
            var errorMessage = await requestManager.GetThirdPartyResultMessages(SahandConst.SourceName, error.Code);

            return new ErrorItemWithValue()
            {
                Code = errorMessage.RsCode,
                Desc = error.Description,
                ParamName = error.Param,
                ParamPath = props.FirstOrDefault(p => p.Key.IndexOf(error.Param, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? error.Param,
                Values = error.Values
            };
        }

        #endregion
    }
}
