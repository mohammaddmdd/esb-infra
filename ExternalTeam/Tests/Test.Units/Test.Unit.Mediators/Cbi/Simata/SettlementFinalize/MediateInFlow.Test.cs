using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Safteh.SettlementFinalize.Shared;
using Mediator.Ex.Safteh.SettlementFinalize.Models;
using Test.Unit.Mediators.Cbi.Simata.SettlementFinalize.Models;
using Test.Unit.Mediators.Cbi.Simata.SettlementFinalize.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Simata.SettlementFinalize.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementFinalize
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Safteh.SettlementFinalize.Mediator>
    {
        #region Constructors

        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        #endregion         

        [Theory]
        [MemberData(nameof(RequestIdInputModels.InvalidModels), MemberType = typeof(RequestIdInputModels))]
        public async Task MediateInFlow_GenerateInValidRequestId_ThrowException(InputTest inputTest) => await GenerateInValidTest(inputTest);

        [Theory]
        [MemberData(nameof(SignedPdfInputModels.InvalidModels), MemberType = typeof(SignedPdfInputModels))]
        public async Task MediateInFlow_GenerateInValidSignedPdf_ThrowException(InputTest inputTest) => await GenerateInValidTest(inputTest);

        [Theory]
        [MemberData(nameof(ClientInfoInputModels.InvalidModels), MemberType = typeof(ClientInfoInputModels))]
        public async Task MediateInFlow_GenerateInValidClientInfo_ThrowException(InputTest inputTest) => await GenerateInValidTest(inputTest);

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest) => await GenerateValidTest(inputTest);

        #region Private Methods

        public async Task GenerateValidTest(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
            {
                inputRequest = inputTest.RequestBody;
            }
            
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey(SaftehConst.TerminalId));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey(SaftehConst.Token));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey(SaftehConst.ClientInfo));

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var expected = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var response = ObjectComparer.Compare(actual, expected);
            Assert.True(response.Count == 0);
        }

        public async Task GenerateInValidTest(InputTest inputTest)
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
                
        private void FillOptionsData()
        {            
            DispatcherMessage.ApiOptions[SaftehConst.SaftehTerminalId] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.SetExtraValue(SaftehConst.SaftehToken, RandomGenerator.StringMaker.Get());
        }

        #endregion
    }
}
