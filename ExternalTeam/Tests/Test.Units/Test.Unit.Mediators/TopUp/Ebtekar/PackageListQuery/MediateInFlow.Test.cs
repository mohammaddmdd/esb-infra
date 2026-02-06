using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery.Shares;
using Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery.Builders.RequestModelBuilder;
using Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Topup.Ebtekar.PackageListQuery.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.SetExtraValue("TopupEbtekarToken", $"bearer {RandomGenerator.StringMaker.Get()}");
        }

        [Theory]
        [MemberData(nameof(OperatorInput.InvalidModels), MemberType = typeof(OperatorInput))]
        public async Task MediateInFlow_GenerateInvalidOperator_ThrowsException(InputTest inputTest)

        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                foreach (var path in inputTest.ExtraData)
                {
                    if (!string.IsNullOrEmpty(path.ToString()))
                        Assert.Contains(path.ToString(), actual.ErrorList.Select(x => x.ParamPath));
                }
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var outputRequestExpected = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());

            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Get, DispatcherMessage.HttpMethod);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            var header = $"{DispatcherMessage.GetExtraValue<string>("TopupEbtekarToken")}";
            DispatcherMessage.RequestHeaders.TryGetValue("Authorization", out var actualAuth);
            Assert.Equal(header, actualAuth.First());
            Assert.Equal(outputRequestExpected["Operator"], DispatcherMessage.EndPointModel.QueryStrings["Operator"]);
        }

    }
}
