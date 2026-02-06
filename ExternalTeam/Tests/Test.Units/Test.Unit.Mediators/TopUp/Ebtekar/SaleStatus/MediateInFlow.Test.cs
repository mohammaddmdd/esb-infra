using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Builders.RequestModelBuilder;
using Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Topup.Ebtekar.SaleStatus.Mediator>
    {
        [Theory]
        [MemberData(nameof(SaleIDInputModels.InvalidModels), MemberType = typeof(SaleIDInputModels))]
        public async Task MediateInFlow_GenerateInvalidSaleID_ThrowsException(InputTest inputTest) => await HandleException(inputTest);

        private async Task HandleException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.SetExtraValue("TopupEbtekarToken", RandomGenerator.StringMaker.Get());
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestTest>();
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.GetExtraValue<string>("TopupEbtekarToken"), DispatcherMessage.RequestHeaders["Authorization"].FirstOrDefault());

            var expectedQueryString = OutputRequestTest.Set(inputRequest);
            Assert.Equal(expectedQueryString["SaleID"], DispatcherMessage.EndPointModel.QueryStrings["SaleID"]);
            Assert.Equal(expectedQueryString["Operator"], DispatcherMessage.EndPointModel.QueryStrings["Operator"]);
        }

        [Theory]
        [MemberData(nameof(OperatorInputModels.ValidModels), MemberType = typeof(OperatorInputModels))]
        public async Task MediateInFlow_GenerateValidOperator_SuccessInflow(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.SetExtraValue("TopupEbtekarToken", RandomGenerator.StringMaker.Get());
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestTest>();
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.GetExtraValue<string>("TopupEbtekarToken"), DispatcherMessage.RequestHeaders["Authorization"].FirstOrDefault());

            var expectedQueryString = OutputRequestTest.Set(inputRequest);
            Assert.Equal(expectedQueryString["SaleID"], DispatcherMessage.EndPointModel.QueryStrings["SaleID"]);
        }
    }
}
