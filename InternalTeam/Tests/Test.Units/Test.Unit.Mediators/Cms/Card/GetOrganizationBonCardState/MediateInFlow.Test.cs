using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cms.Card.GetOrganizationBonCardState.Builders.RequestModelBuilder;
using System.Collections.Generic;
using Test.Unit.Mediators.Cms.Card.GetOrganizationBonCardState.Shared;

namespace Test.Unit.Mediators.Cms.Card.GetOrganizationBonCardState
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Cms.GetOrganizationBonCardState.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }
        [Theory]
        [MemberData(nameof(CustomerNumber.InFlowInvalidData), MemberType = typeof(CustomerNumber))]
        public async Task MediateInFlow_GenerateInvalidDataCustomerNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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
        [MemberData(nameof(CardNumber.InFlowInvalidData), MemberType = typeof(CardNumber))]
        public async Task MediateInFlow_GenerateInvalidDataCardNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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
        [MemberData(nameof(OrganizationId.InFlowInvalidData), MemberType = typeof(OrganizationId))]
        public async Task MediateInFlow_GenerateInvalidDataOrganizationId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointModel.QueryStrings;

            Assert.Equal("getOrganizationBonCardState", actual["serviceName"]);
            Assert.Equal(DispatcherMessage.ApiOptions["CMSHttpUsername"], actual["userName"]);
            Assert.Equal(DispatcherMessage.ApiOptions["CMSHttpPassword"], actual["password"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CustomerNumber"), actual["customerNumber"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OrganizationId"), actual["organizationId"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardNumber"), actual["cardPAN"]);

        }
        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>();
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Consts.Username,RandomGenerator.StringMaker.Get()},
                { Consts.Password,RandomGenerator.StringMaker.Get()},
                
             };
        }
        #endregion
    }
}
