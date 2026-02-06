using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cms.GetOrganizationBonCards.Builders;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.GetOrganizationBonCards
{
    public class MediatorInflowTests : MediatorInitializer<Mediator.In.Cms.GetOrganizationBonCards.Mediator>
    {
        public MediatorInflowTests()
        {
            FillOptionsData();
        }


        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointModel.QueryStrings;

            Assert.Equal("getOrganizationBonCards", actual["serviceName"]);
            Assert.Equal(DispatcherMessage.ApiOptions["CMSHttpUsername"], actual["userName"]);
            Assert.Equal(DispatcherMessage.ApiOptions["CMSHttpPassword"], actual["password"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CustomerNumber"), actual["customerNumber"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OrganizationId"), actual["organizationId"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardNumber"), actual["cardPAN"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("IssueDateFrom"), actual["issueDateFrom"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("IssueDateTo"), actual["issueDateTo"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardState"), actual["cardState"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FirstResult"), actual["firstResult"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("MaxResult"), actual["maxResult"]);
        }


        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.FailureModel),MemberType =typeof(BaseRequestModelBuilder))]
        public async Task MediateInflow_InvalidData_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }

            catch (MediatorException ex)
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

        //todo: add test for pod cars checking
        private void FillOptionsData()
        {
            DispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>();
            DispatcherMessage.ApiOptions["CMSHttpUsername"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CMSHttpPassword"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["BankName"]= RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["PodProductList"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["PodCmsUrl"] = RandomGenerator.StringMaker.Get(); 

        }
    }
}
