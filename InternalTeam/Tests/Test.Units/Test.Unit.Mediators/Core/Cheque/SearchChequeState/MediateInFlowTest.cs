using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Cheque.SearchChequeState.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Cheque.SearchChequeState.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.SearchChequeState
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.SearchChequeState.Mediator>
    {
        public MediateInFlowTest()
        {
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"] = RandomGenerator.StringMaker.Get();
        }

        [Theory]
        [MemberData(nameof(NationalCode.InFlowInvalidData), MemberType = typeof(NationalCode))]
        public async Task MediateInFlow_InvalidNationalCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(SayadId.InFlowInvalidData), MemberType = typeof(SayadId))]
        public async Task MediateInFlow_InvalidSayadId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(OptionalFirstIndex.InFlowValidData), MemberType = typeof(OptionalFirstIndex))]
        public async Task MediateInFlow_ValidDataWithNullFirstIndex_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalRequestCount.InFlowValidData), MemberType = typeof(OptionalRequestCount))]
        public async Task MediateInFlow_ValidDataWithNullRequestCount_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalAscension.InFlowValidData), MemberType = typeof(OptionalAscension))]
        public async Task MediateInFlow_ValidDataWithNullAscension_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }

        #region Private Method
        private async Task Assertions(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);

            var actualOutputRequest = await DispatcherMessage.X_Www_Form_Urlencoded_Content.XmlDeserialize<CoreRequestModel>();
            var usecases = actualOutputRequest.Usecases;
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], usecases.Username);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], usecases.Password);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], usecases.Ip);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], usecases.CurrentBranch);

            var parameters = usecases.Usecase.Request.Parameter;
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("NationalCode"), parameters.Single(p => p.Key == "nationalCode").Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SayadId"), parameters.Single(p => p.Key == "sayadSerialNumber").Value);

            var firstIndex = inputTest.RequestBody.GetJsonStrPropValue("FirstIndex");
            if (string.IsNullOrEmpty(firstIndex))
            {
                Assert.Equal("0", parameters.Single(p => p.Key == "firstIndex").Value);
            }
            else
            {
                Assert.Equal(firstIndex, parameters.Single(p => p.Key == "firstIndex").Value);
            }

            var requestCount = inputTest.RequestBody.GetJsonStrPropValue("RequestCount");
            if (string.IsNullOrEmpty(requestCount))
            {
                Assert.Equal("7", parameters.Single(p => p.Key == "requestCount").Value);
            }
            else
            {
                Assert.Equal(requestCount, parameters.Single(p => p.Key == "requestCount").Value);
            }
        }
        #endregion
    }
}
