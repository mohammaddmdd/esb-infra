using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.SamaCheque.GetMinChequeInfo.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.SamaCheque.GetMinChequeInfo.Models.SubModels;
using Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models;
using Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Shares;
using Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models.SubModels;
using Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.SamaCheque.GetMinChequeInfo.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.StringUnSuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_StringUnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            var expectedResponse = (await inputTest.RequestBody?.XmlDeserialize<ResponseTest>())?.Body?.GetMinimumChequeInfoByIdChequeResponse?.GetMinimumChequeInfoByIdChequeResult;



            var (message, errors) = await CalculateErrorListAsync(RequestManager, expectedResponse);
            var expectedResult = UnsuccessResultTest.Create(message, expectedResponse, errors);
            var actualRes = DispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResult>();

            var compareResult = ObjectComparer.Compare(actualRes, expectedResult);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.StringUnSuccessfulModelMultiError), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_StringUnSuccessfulResponseMultiError_UnSuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expectedResponse = (await inputTest.RequestBody?.XmlDeserialize<ResponseTest>())?.Body?.GetMinimumChequeInfoByIdChequeResponse?.GetMinimumChequeInfoByIdChequeResult;



            var (message, errors) = await CalculateErrorListAsync(RequestManager, expectedResponse);
            var expectedResult = UnsuccessResultTest.Create(message, expectedResponse, errors);
            var actualRes = DispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResult>();

            var compareResult = ObjectComparer.Compare(actualRes, expectedResult);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.StringSuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_StringSuccessfulResponse_SuccessfulResult(InputTest inputTest)
        {

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var message = await RequestManager.GetResultMessageByRsCode((int)RsCodeTypeTest.SuccessResult);
            var expectedResponse = (await inputTest.RequestBody?.XmlDeserialize<ResponseTest>())?.Body?.GetMinimumChequeInfoByIdChequeResponse?.GetMinimumChequeInfoByIdChequeResult;
            var expectedResult = SuccessResultTest.Create(message, expectedResponse);
            var actualRes = DispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResult>();

            var compareResult = ObjectComparer.Compare(actualRes, expectedResult);
            Assert.Empty(compareResult);
        }
        [Fact]
        public async Task MediateOutFlow_InvalidResponseModel_InvalidData()
        {
            try
            {
                var inputResponse = $@"{RandomGenerator.StringMaker.Get()}";
                DispatcherMessage.EndPointResponse = inputResponse;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }

        }
        [Fact]
        public async Task MediateOutFlow_InvalidEmptyResponseModel_InvalidData()
        {
            try
            {
                var inputResponse = $@"'{RandomGenerator.StringMaker.Get(4)}':{RandomGenerator.StringMaker.Get(4)}";
                DispatcherMessage.EndPointResponse = inputResponse;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        #region Private Method

        private async Task<(Message, List<ErrorItem>)> CalculateErrorListAsync(IRequestManager requestManager, GetMinimumChequeInfoByIdChequeResultTest response)
        {
            var errors = response.ErrorList.Error;
            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypeTest.OperationFailedProblem);

            if (errors == null || !errors.Any())
                return (message, null);

            else if (errors.Count == 1 && string.IsNullOrWhiteSpace(errors.FirstOrDefault().Field))
            {
                message = await requestManager.GetThirdPartyResultMessages(MediatorConstTest.SourceName, errors.FirstOrDefault().ErrorCode);
                return (message, null);
            }
            else
            {
                var errorList = new List<ErrorItem>();

                foreach (var item in errors)
                {
                    var errorMessage = await requestManager.GetThirdPartyResultMessages(MediatorConstTest.SourceName, item.ErrorCode);

                    errorList.Add(new ErrorItem
                    {
                        Code = errorMessage.RsCode,
                        Desc = errorMessage.FaMessage,
                        ParamName = string.IsNullOrWhiteSpace(item.Field) ? null : item.Field,
                        ParamPath = string.IsNullOrWhiteSpace(item.Field) ? null : item.Field
                    });
                }
                return (message, errorList);
            }

        }
        #endregion
    }
}
