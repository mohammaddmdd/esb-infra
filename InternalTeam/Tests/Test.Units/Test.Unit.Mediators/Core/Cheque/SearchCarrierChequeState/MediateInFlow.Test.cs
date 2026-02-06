using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Cheque.SearchCarrierChequeState.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.Cheque.SearchCarrierChequeState.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Cheque.SearchCarrierChequeState.Shared;

using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Test.Unit.Mediators.Core.Cheque.SearchCarrierChequeState
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.SearchCarrierChequeState.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }
        [Theory]
        [MemberData(nameof(NationalCode.InFlowInvalidData), MemberType = typeof(NationalCode))]
        public async Task MediateInFlow_GenerateInvalidNationalCode_ThrowsException(InputTest inputTest)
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
        public async Task MediateInFlow_ValidDataWithOptionalFirstIndex_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalRequestCount.InFlowValidData), MemberType = typeof(OptionalRequestCount))]
        public async Task MediateInFlow_ValidDataWithOptionalRequestCount_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalSayadId.InFlowValidData), MemberType = typeof(OptionalSayadId))]
        public async Task MediateInFlow_ValidDataWithOptionalSayadId_Success(InputTest inputTest)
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
        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Consts.CoreUsername,RandomGenerator.StringMaker.Get()},
                { Consts.CorePassword,RandomGenerator.StringMaker.Get()},
                { Consts.CoreIP,RandomGenerator.StringMaker.Get()},
                { Consts.CoreCurrentBranch,RandomGenerator.StringMaker.Get()},
             };
        }
        private async Task Assertions(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(Consts.UrlEncodedContentType, DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);

            var actualOutputRequest = await DispatcherMessage.X_Www_Form_Urlencoded_Content.XmlDeserialize<CoreRequestModel>();
            var usecases = actualOutputRequest.Usecases;
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreUsername], usecases.Username);
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CorePassword], usecases.Password);
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreIP], usecases.Ip);
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreCurrentBranch], usecases.CurrentBranch);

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
