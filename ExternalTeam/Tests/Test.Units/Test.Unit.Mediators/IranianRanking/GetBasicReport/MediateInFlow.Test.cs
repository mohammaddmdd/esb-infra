using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.IranianRanking.GetBasicReport.Models;
using Test.Unit.Mediators.IranianRanking.GetBasicReport.Models;
using Test.Unit.Mediators.IranianRanking.GetBasicReport.Builders.RequestModelBuilder;
using Test.Unit.Mediators.IranianRanking.GetBasicReport.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.IranianRanking.GetBasicReport
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.IranianRanking.GetBasicReport.Mediator>
    {
        [Theory]
        [MemberData(nameof(RequestTrackingTokenInput.InvalidModels), MemberType = typeof(RequestTrackingTokenInput))]
        public async Task MediateInFlow_GenerateInvalidBranchCodeInput_ThrowsException(InputTest inputTest) => await GenerateInvalidFlow(inputTest);
        
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;
            DispatcherMessage.SetExtraValue("IranianRankingToken", $"bearer {RandomGenerator.StringMaker.Get()}");
            var input = inputRequest.JsonDeserialize<InputRequestTest>();
            DispatcherMessage.BodyBytes = inputRequest.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var outputRequestExpected = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Get, DispatcherMessage.HttpMethod);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);

            var header = $"{DispatcherMessage.GetExtraValue<string>("IranianRankingToken")}";
            DispatcherMessage.RequestHeaders.TryGetValue("Authorization", out var actualAuth);
            Assert.Equal(header, actualAuth.First());
            Assert.Equal(outputRequestExpected["RequestTrackingToken"], DispatcherMessage.EndPointModel.QueryStrings["RequestTrackingToken"]);
        }


        #region PRIVATE METHODS

        private async Task GenerateInvalidFlow(InputTest inputTest)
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
        #endregion
    }
}
