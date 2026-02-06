using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Safteh.SettlementRequest.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Models;
using Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementRequest
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Safteh.SettlementRequest.Mediator>
    {
        [Theory]
        [MemberData(nameof(ClientInfoInput.InvalidData), MemberType = typeof(ClientInfoInput))]
        public async Task MediateInFlow_GenerateInvalidClientInfo_ThrowsException(InputTest inputTest) => await GenerateInvalid(inputTest);
        [Theory]
        [MemberData(nameof(PromissoryIdInput.InvalidData), MemberType = typeof(PromissoryIdInput))]
        public async Task MediateInFlow_GenerateInvalidPromissoryId_ThrowsException(InputTest inputTest) => await GenerateInvalid(inputTest);
        [Theory]
        [MemberData(nameof(OwnerNNInput.InvalidData), MemberType = typeof(OwnerNNInput))]
        public async Task MediateInFlow_GenerateInvalidOwnerNN_ThrowsException(InputTest inputTest) => await GenerateInvalid(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_ValidData(InputTest inputTest)
        {
            var inputRequestTest = JsonConvert.DeserializeObject<InputRequestTest>(inputTest.RequestBody);
            var token = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions.Add("SaftehTerminalId", SystemSettings.RequestManagerOptions.MediatorOptions["SaftehTerminalId"]);
            DispatcherMessage.SetExtraValue("SaftehToken", token);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("terminalId"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("token"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("clientInfo"));
            Assert.Equal(inputRequestTest.ClientInfo, DispatcherMessage.RequestHeaders.First(x => x.Key == "clientInfo").Value.First());
            Assert.Equal(token, DispatcherMessage.RequestHeaders.First(x => x.Key == "token").Value.First());
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            var actualBody = JsonConvert.DeserializeObject<OutputRequest>(DispatcherMessage.SecondaryBodyBytes.ConvertToString());
            var expected = OutputRequestTest.Create(inputRequestTest);
            var compareResult = ObjectComparer.Compare(actualBody, expected);
            Assert.Empty(compareResult);
        }
        [Theory]
        [MemberData(nameof(OwnerSanaCodeInput.ValidData), MemberType = typeof(OwnerSanaCodeInput))]
        public async Task MediateInFlow_GenerateValidModelWithEmptyOwnerSanaCode_ValidData(InputTest inputTest)
        {
            var inputRequestTest = JsonConvert.DeserializeObject<InputRequestTest>(inputTest.RequestBody);
            var token = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions.Add("SaftehTerminalId", SystemSettings.RequestManagerOptions.MediatorOptions["SaftehTerminalId"]);
            DispatcherMessage.SetExtraValue("SaftehToken", token);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("terminalId"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("token"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("clientInfo"));
            Assert.Equal(inputRequestTest.ClientInfo, DispatcherMessage.RequestHeaders.First(x => x.Key == "clientInfo").Value.First());
            Assert.Equal(token, DispatcherMessage.RequestHeaders.First(x => x.Key == "token").Value.First());
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            var actualBody = JsonConvert.DeserializeObject<OutputRequest>(DispatcherMessage.SecondaryBodyBytes.ConvertToString());
            Assert.True(string.IsNullOrWhiteSpace(actualBody.OwnerSanaCode));
            var expected = OutputRequestTest.Create(inputRequestTest);
            var compareResult = ObjectComparer.Compare(actualBody, expected);
            Assert.Empty(compareResult);
        }
        [Theory]
        [MemberData(nameof(SettlementAmountInput.ValidData), MemberType = typeof(SettlementAmountInput))]
        public async Task MediateInFlow_GenerateValidModelWithNullSettlementAmount_ValidData(InputTest inputTest)
        {
            var inputRequestTest = JsonConvert.DeserializeObject<InputRequestTest>(inputTest.RequestBody);
            var token = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions.Add("SaftehTerminalId", SystemSettings.RequestManagerOptions.MediatorOptions["SaftehTerminalId"]);
            DispatcherMessage.SetExtraValue("SaftehToken", token);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("terminalId"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("token"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("clientInfo"));
            Assert.Equal(inputRequestTest.ClientInfo, DispatcherMessage.RequestHeaders.First(x => x.Key == "clientInfo").Value.First());
            Assert.Equal(token, DispatcherMessage.RequestHeaders.First(x => x.Key == "token").Value.First());
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            var actualBody = JsonConvert.DeserializeObject<OutputRequest>(DispatcherMessage.SecondaryBodyBytes.ConvertToString());
            Assert.Null(actualBody.SettlementAmount);
            var expected = OutputRequestTest.Create(inputRequestTest);
            var compareResult = ObjectComparer.Compare(actualBody, expected);
            Assert.Empty(compareResult);
        }

        #region PRIVATE METHODS
        private async Task GenerateInvalid(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {

                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponseWithValue>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        #endregion
    }
}
