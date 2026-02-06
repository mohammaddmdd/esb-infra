using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.CMS.Pol.CalculateFeeAmount.Builders.RequestModels;
using System.Collections.Generic;

namespace Test.Unit.Mediators.CMS.Pol.CalculateFeeAmount
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Pol.CalculateFeeAmount.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderAmount.InFlowInvalidData), MemberType = typeof(RequestModelBuilderAmount))]
        public async Task MediateInFlow_GenerateInvalidDataAmount_ThrowsException(InputTest inputTest)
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
            Assert.Equal("text/plain", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointModel.QueryStrings;

            Assert.Equal("polCalculateFeeAmount", actual["serviceName"]);
            Assert.Equal(DispatcherMessage.ApiOptions["CMSHttpUsername"], actual["userName"]);
            Assert.Equal(DispatcherMessage.ApiOptions["CMSHttpPassword"], actual["password"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Amount"), actual["amount"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CustomerNumber"), actual["customerNumber"]);
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderOptionalCustomerNumber.InFlowValidData), MemberType = typeof(RequestModelBuilderOptionalCustomerNumber))]
        public async Task MediateInFlow_ValidData_EmptyOrNullCustomerNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Equal("text/plain", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointModel.QueryStrings;

            Assert.Equal("polCalculateFeeAmount", actual["serviceName"]);
            Assert.Equal(DispatcherMessage.ApiOptions["CMSHttpUsername"], actual["userName"]);
            Assert.Equal(DispatcherMessage.ApiOptions["CMSHttpPassword"], actual["password"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Amount"), actual["amount"]);
            Assert.Equal(string.Empty, actual["customerNumber"]);
        }

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>();
            DispatcherMessage.ApiOptions["CMSHttpUsername"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CMSHttpPassword"] = RandomGenerator.StringMaker.Get();
        }

        #endregion
    }
}
