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
using Mediator.Ex.IranianRanking.RegisterBasicReport.Models;
using Test.Unit.Mediators.IranianRanking.RegisterBasicReport.Models;
using Test.Unit.Mediators.IranianRanking.RegisterBasicReport.Builders.RequestModelBuilder;
using Test.Unit.Mediators.IranianRanking.RegisterBasicReport.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.IranianRanking.RegisterBasicReport
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.IranianRanking.RegisterBasicReport.Mediator>
    {
        [Theory]
        [MemberData(nameof(BranchCodeInput.InvalidModels), MemberType = typeof(BranchCodeInput))]
        public async Task MediateInFlow_GenerateInvalidBranchCodeInput_ThrowsException(InputTest inputTest) => await GenerateInvalidFlow(inputTest);
        [Theory]
        [MemberData(nameof(NationalCodeInput.InvalidModels), MemberType = typeof(NationalCodeInput))]
        public async Task MediateInFlow_GenerateInvalidNationalCodeInput_ThrowsException(InputTest inputTest) => await GenerateInvalidFlow(inputTest);
        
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

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            var header = $"{DispatcherMessage.GetExtraValue<string>("IranianRankingToken")}";
            DispatcherMessage.RequestHeaders.TryGetValue("Authorization", out var actualAuth);
            Assert.Equal(header, actualAuth.First());
            var outputRequestExpected = OutputRequestTest.Create(input);
            var outputRequestActual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(outputRequestActual, outputRequestExpected);
            Assert.Empty(compareResult);
        }


        [Theory]
        [MemberData(nameof(UserNameInput.ValidModels), MemberType = typeof(UserNameInput))]
        public async Task MediateInFlow_GenerateValidModelWithEmptyUserName_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;
            DispatcherMessage.SetExtraValue("IranianRankingToken", $"bearer {RandomGenerator.StringMaker.Get()}");
            var input = inputRequest.JsonDeserialize<InputRequestTest>();
            DispatcherMessage.BodyBytes = input.ToJson().ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            var header = $"{DispatcherMessage.GetExtraValue<string>("IranianRankingToken")}";
            DispatcherMessage.RequestHeaders.TryGetValue("Authorization", out var actualAuth);
            Assert.Equal(header, actualAuth.First());
            var outputRequestExpected = OutputRequestTest.Create(input);
            var outputRequestActual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(outputRequestActual, outputRequestExpected);
            Assert.Empty(compareResult);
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
