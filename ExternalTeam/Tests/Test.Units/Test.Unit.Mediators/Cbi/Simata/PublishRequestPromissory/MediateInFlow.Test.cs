using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.Options;
using Mediator.Ex.Safteh.PublishRequestPromissory.Models;
using Test.Unit.Mediators.Cbi.Simata.PublishRequestPromissory.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Cbi.Simata.PublishRequestPromissory
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Safteh.PublishRequestPromissory.Mediator>
    {
        [Theory]
        [MemberData(nameof(IssuerType.InvalidModel), MemberType = typeof(ClientInfo))]
        public async Task MediateInFlow_GenerateInvalidIssuerType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(IssuerFullName.InvalidModel), MemberType = typeof(ClientInfo))]
        public async Task MediateInFlow_GenerateInvalidIssuerFullName_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(IssuerAddress.InvalidModel), MemberType = typeof(ClientInfo))]
        public async Task MediateInFlow_GenerateInvalidIssuerAddress_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RecipientAddress.InvalidModel), MemberType = typeof(ClientInfo))]
        public async Task MediateInFlow_GenerateInvalidRecipientAddress_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RecipientFullName.InvalidModel), MemberType = typeof(ClientInfo))]
        public async Task MediateInFlow_GenerateInvalidRecipientFullName_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(ClientInfo.InvalidModel), MemberType = typeof(ClientInfo))]
        public async Task MediateInFlow_GenerateInvalidClientInfo_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RecipientType.InvalidModel), MemberType = typeof(ClientInfo))]
        public async Task MediateInFlow_GenerateInvalidRecipientType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(ClientInfo.StringInvalidModel), MemberType = typeof(ClientInfo))]
        public async Task MediateInFlow_GenerateInvalidStringClientInfo_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(IssuerNN.InvalidModel), MemberType = typeof(IssuerNN))]
        public async Task MediateInFlow_GenerateInvalidIssuerNN_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(IssuerNN.StringInvalidModel), MemberType = typeof(IssuerNN))]
        public async Task MediateInFlow_GenerateStringInvalidIssuerNN_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RecipientNN.StringInvalidModel), MemberType = typeof(RecipientNN))]
        public async Task MediateInFlow_GenerateStringInvalidRecipientNN_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RecipientNN.InvalidModel), MemberType = typeof(RecipientNN))]
        public async Task MediateInFlow_GenerateInvalidRecipientNN_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(RecipientCellphone.InvalidModel), MemberType = typeof(RecipientCellphone))]
        public async Task MediateInFlow_GenerateInvalidRecipientCellphone_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(IssuerCellphone.InvalidModel), MemberType = typeof(IssuerCellphone))]
        public async Task MediateInFlow_GenerateInvalidIssuerCellphone_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(DueDate.StringInvalidModel), MemberType = typeof(DueDate))]
        public async Task MediateInFlow_GenerateStringInvalidDueDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(DueDate.InvalidModel), MemberType = typeof(DueDate))]
        public async Task MediateInFlow_GenerateInvalidDueDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add("SaftehTerminalId", SystemSettings.RequestManagerOptions.MediatorOptions["SaftehTerminalId"]);
            DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("terminalId"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("token"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("clientInfo"));
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.StringSuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_StringSuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add("SaftehTerminalId", SystemSettings.RequestManagerOptions.MediatorOptions["SaftehTerminalId"]);
            DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("terminalId"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("token"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("clientInfo"));
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
        }
    }
}
