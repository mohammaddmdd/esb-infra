using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Builders.Response;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;
using Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Mediators
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Samat.SendOrginalAmountForTashilat.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedTheory), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponse_FailedResult(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expectedString = inputTest.RequestBody;
            var expectedXml = expectedString.LoadXml();
            var expectedJson = await expectedString.XmlDeserialize<ResponseTest>();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            var actualErrorList = actual.GetJsonPropValue("ErrorList")?.JsonDeserialize<List<ErrorItem>>();
            var expectedErrorList = expectedJson?.Body?.SendOrginalAmountForTashilatResponse?.SendOrginalAmountForTashilatResult?.Errors;
            var expectedEsbErrorList = expectedErrorList?.Error.Select(async er => await RequestManager.GetThirdPartyResultMessages("Samat", er.ErrorCd));

            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());

            Assert.Equal(expectedXml.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("ErrorList") != null);
            Assert.Equal(expectedXml.GetXmlPropValue("ReturnValue").ToBool(), actual.GetJsonPropValue("IsSuccess").ToBool());

            foreach (var item in expectedEsbErrorList)
            {
                Assert.Contains(item.Result.RsCode, actualErrorList.Select(e => e.Code));
            }
        }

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
            Assert.Equal(expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("ErrorList") == null);
            Assert.Equal(expected.GetXmlPropValue("ReturnValue").ToBool(), actual.GetJsonPropValue("IsSuccess").ToBool());
        }

        #region PrivateMethods
        private void AddApiOptions()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions.Add("SamatUsername", SystemSettings.RequestManagerOptions.MediatorOptions["SamatUsername"]);
            DispatcherMessage.ApiOptions.Add("SamatPassword", SystemSettings.RequestManagerOptions.MediatorOptions["SamatPassword"]);
        }
        #endregion
    }
}
