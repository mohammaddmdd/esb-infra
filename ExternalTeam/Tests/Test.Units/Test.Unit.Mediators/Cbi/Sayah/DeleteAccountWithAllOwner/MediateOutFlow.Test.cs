using ServiceBus.ApiGateway.Core.Business.Options;
using System.Collections.Generic;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;
using System.Linq;
using Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Builders.ResponseModelBuilder;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Models;
using System;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Sayah.DeleteAccountWithAllOwner.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedTheory), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponse_FailedResult(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expectedStr = inputTest.RequestBody;
            var expectedXml = expectedStr.LoadXml();
            var expectedJson = await expectedStr.XmlDeserialize<ResponseTest>();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            var actualErrorList = actual.GetJsonPropValue("ErrorList")?.JsonDeserialize<List<ErrorItem>>();
            var expectedErrorList = expectedJson?.Body?.DeleteAccountWithAllOwnerResponse?.DeleteAccountWithAllOwnerResult?.Errors;
            var expectedEsbErrorList = expectedErrorList?.Error.Select(async er => await RequestManager.GetThirdPartyResultMessages("Sayah", er.ErrorCd));

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());

            Assert.Equal(expectedXml.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("ErrorList") != null);
            Assert.Equal(expectedXml.GetXmlPropValue("ReturnValue").ToBool(), actual.GetJsonPropValue("IsSuccess").ToBool());

            foreach (var item in expectedEsbErrorList)
            {
                Assert.Contains(item.Result.RsCode,actualErrorList.Select(e=>e.Code));
                Assert.Contains(item.Result.FaMessage, actualErrorList.Select(e => e.Desc));
            }
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessTheory), MemberType = typeof(BaseResponseModelBuilder))]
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
            Assert.Equal(inputTest.RsCode.Single(),actual.GetJsonPropValue("RsCode").ToInt());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            Assert.Equal(expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("ErrorList")==null);
            Assert.Equal(expected.GetXmlPropValue("ReturnValue").ToBool(), actual.GetJsonPropValue("IsSuccess").ToBool());
        }

        [Fact]
        public async Task MediateOutFlow_EmptyResponse_UnknownErrorResult()
        {
            try
            {
                DispatcherMessage.EndPointResponse = @"";
                AddApiOptions();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Null(actual.ErrorList);
            }
        }

        #region PrivateMethods
        private void AddApiOptions()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions.Add("SayahUsername", SystemSettings.RequestManagerOptions.MediatorOptions["SayahUsername"]);
            DispatcherMessage.ApiOptions.Add("SayahPassword", SystemSettings.RequestManagerOptions.MediatorOptions["SayahPassword"]);
        }
        #endregion
    }
}
