using ServiceBus.ApiGateway.Core.Business.Options;
using System.Collections.Generic;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;
using System.Linq;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Builders.ResponseModelBuilder;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Samat.SendTashilatVariz.Mediator>
    {

        [Fact]
        public async Task MediateOutFlow_NullResponse_FailedResult()
        {
            try
            {
                string strResponse = null;
                DispatcherMessage.EndPointResponse = strResponse;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedTheoryOf149), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Failed149Response_FailedResult(InputTest inputTest) => await ExecuteFailedsTheory(inputTest, false);

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedTheoryOf426), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Failed426Response_FailedResult(InputTest inputTest) => await ExecuteFailedsTheory(inputTest);
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedTheoryOf435), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Failed435Response_FailedResult(InputTest inputTest) => await ExecuteFailedsTheory(inputTest);

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedTheoryOf436), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Failed436Response_FailedResult(InputTest inputTest) => await ExecuteFailedsTheory(inputTest);

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessTheory), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfullResponse_SuccessfulResult(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            AddApiOptions();
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.GetXmlPropValue("HasError").ToBool() && expected.GetXmlPropValue("ReturnValue").ToBool()
                , actual.GetJsonPropValue("ErrorList") == null);
            Assert.Equal(expected.GetXmlPropValue("ReturnValue").ToBool() && !expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("IsSuccess").ToBool());
        }

        #region PrivateMethods
        private async Task ExecuteFailedsTheory(InputTest inputTest, bool errorCodeIsDuplicated = true)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            AddApiOptions();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.Equal(expected.GetXmlPropValue("HasError").ToBool() && !expected.GetXmlPropValue("ReturnValue").ToBool()
               , actual.GetJsonPropValue("ErrorList") != null);
            Assert.Equal(expected.GetXmlPropValue("ReturnValue").ToBool()&& !expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("IsSuccess").ToBool());

            var errorList = actual.GetJsonPropValue("ErrorList[0]").ToJobject();
            var responseErrorCode = expected.GetXmlPropValue("ErrorCd");

            Message esbErrorMessage = null;

            if (errorCodeIsDuplicated)
            {
                var duplicatedKeys = DispatcherMessage.ApiOptions["SamatSendOrginalAmountForTashilatDuplicatedKeys"];
                var duplicatedMappedErrors = duplicatedKeys.Split(",").ToList();
                var errorCode = duplicatedMappedErrors.FirstOrDefault(e => e.Contains(responseErrorCode));
                esbErrorMessage = await RequestManager.GetThirdPartyResultMessages("Samat", errorCode.Substring(errorCode.IndexOf(":") + 1));
            }
            else
                esbErrorMessage = await RequestManager.GetThirdPartyResultMessages("Samat", responseErrorCode);

            Assert.Equal(esbErrorMessage.RsCode.ToString(), errorList.GetJsonPropValue("Code"));
        }
        private void AddApiOptions()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions.Add("SamatSendOrginalAmountForTashilatDuplicatedKeys", SystemSettings.RequestManagerOptions.MediatorOptions["SamatSendOrginalAmountForTashilatDuplicatedKeys"]);
        }
        #endregion
    }
}
