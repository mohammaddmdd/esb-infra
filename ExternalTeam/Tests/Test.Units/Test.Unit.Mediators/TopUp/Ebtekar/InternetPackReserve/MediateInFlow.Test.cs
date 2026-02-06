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
using Mediator.Ex.Topup.Ebtekar.InternetPackReserve.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Builders.RequestModelBuilder;
using Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Topup.Ebtekar.InternetPackReserve.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.SetExtraValue("TopupEbtekarToken", $"bearer {RandomGenerator.StringMaker.Get()}");
        }

        [Theory]
        [MemberData(nameof(AmountInput.InvalidModels), MemberType = typeof(AmountInput))]
        public async Task MediateInFlow_GenerateInvalidAmountInput_ThrowsException(InputTest inputTest) => await GenerateInvalidFlow(inputTest);
        [Theory]
        [MemberData(nameof(OperatorInput.InvalidModels), MemberType = typeof(OperatorInput))]
        public async Task MediateInFlow_GenerateInvalidOperatorInput_ThrowsException(InputTest inputTest) => await GenerateInvalidFlow(inputTest);
        [Theory]
        [MemberData(nameof(PackTypeInput.InvalidModels), MemberType = typeof(PackTypeInput))]
        public async Task MediateInFlow_GenerateInvalidPackTypeInput_ThrowsException(InputTest inputTest) => await GenerateInvalidFlow(inputTest);
        [Theory]
        [MemberData(nameof(PhoneNumberInput.InvalidModels), MemberType = typeof(PhoneNumberInput))]
        public async Task MediateInFlow_GenerateInvalidPhoneNumberInput_ThrowsException(InputTest inputTest) => await GenerateInvalidFlow(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            var input = inputRequest.JsonDeserialize<InputRequestTest>();
            DispatcherMessage.BodyBytes = inputRequest.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("Content-Type", DispatcherMessage.RequestHeaders.Keys);
            var header = $"{DispatcherMessage.GetExtraValue<string>("TopupEbtekarToken")}";
            DispatcherMessage.RequestHeaders.TryGetValue("Authorization", out var actualAuth);
            DispatcherMessage.RequestHeaders.TryGetValue("Content-Type", out var contentType);
            Assert.Equal(header, actualAuth.First());
            Assert.Equal("application/json", contentType.First());
            var outputRequestExpected = OutputRequestTest.Create(input);
            var outputRequestActual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(outputRequestActual, outputRequestExpected);
            Assert.Empty(compareResult);
        }


        [Theory]
        [MemberData(nameof(ExtSaleIDInput.ValidModels), MemberType = typeof(ExtSaleIDInput))]
        public async Task MediateInFlow_GenerateValidModelWithEmptyExtSaleID_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            var input = inputRequest.JsonDeserialize<InputRequestTest>();
            DispatcherMessage.BodyBytes = input.ToJson().ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("Content-Type", DispatcherMessage.RequestHeaders.Keys);
            var header = $"{DispatcherMessage.GetExtraValue<string>("TopupEbtekarToken")}";
            DispatcherMessage.RequestHeaders.TryGetValue("Authorization", out var actualAuth);
            DispatcherMessage.RequestHeaders.TryGetValue("Content-Type", out var contentType);
            Assert.Equal(header, actualAuth.First());
            Assert.Equal("application/json", contentType.First());
            var outputRequestExpected = OutputRequestTest.Create(input);
            var outputRequestActual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(outputRequestActual, outputRequestExpected);
            Assert.Empty(compareResult);
        }


        [Theory]
        [MemberData(nameof(SaleDescriptionInput.ValidModels), MemberType = typeof(SaleDescriptionInput))]
        public async Task MediateInFlow_GenerateValidModelWithEmptySaleDescription_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            var input = inputRequest.JsonDeserialize<InputRequestTest>();
            DispatcherMessage.BodyBytes = input.ToJson().ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("Content-Type", DispatcherMessage.RequestHeaders.Keys);
            var header = $"{DispatcherMessage.GetExtraValue<string>("TopupEbtekarToken")}";
            DispatcherMessage.RequestHeaders.TryGetValue("Authorization", out var actualAuth);
            DispatcherMessage.RequestHeaders.TryGetValue("Content-Type", out var contentType);
            Assert.Equal(header, actualAuth.First());
            Assert.Equal("application/json", contentType.First());
            var outputRequestExpected = OutputRequestTest.Create(input);
            var outputRequestActual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(outputRequestActual, outputRequestExpected);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(CardNoInput.ValidModels), MemberType = typeof(CardNoInput))]
        public async Task MediateInFlow_GenerateValidModelWithEmptyCardNo_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            var input = inputRequest.JsonDeserialize<InputRequestTest>();
            DispatcherMessage.BodyBytes = input.ToJson().ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("Content-Type", DispatcherMessage.RequestHeaders.Keys);
            var header = $"{DispatcherMessage.GetExtraValue<string>("TopupEbtekarToken")}";
            DispatcherMessage.RequestHeaders.TryGetValue("Authorization", out var actualAuth);
            DispatcherMessage.RequestHeaders.TryGetValue("Content-Type", out var contentType);
            Assert.Equal(header, actualAuth.First());
            Assert.Equal("application/json", contentType.First());
            var outputRequestExpected = OutputRequestTest.Create(input);
            var outputRequestActual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(outputRequestActual, outputRequestExpected);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(CardTypeInput.ValidModels), MemberType = typeof(CardTypeInput))]
        public async Task MediateInFlow_GenerateValidModelWithEmptyCardType_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            var input = inputRequest.JsonDeserialize<InputRequestTest>();
            DispatcherMessage.BodyBytes = input.ToJson().ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("Content-Type", DispatcherMessage.RequestHeaders.Keys);
            var header = $"{DispatcherMessage.GetExtraValue<string>("TopupEbtekarToken")}";
            DispatcherMessage.RequestHeaders.TryGetValue("Authorization", out var actualAuth);
            DispatcherMessage.RequestHeaders.TryGetValue("Content-Type", out var contentType);
            Assert.Equal(header, actualAuth.First());
            Assert.Equal("application/json", contentType.First());
            var outputRequestExpected = OutputRequestTest.Create(input);
            var outputRequestActual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(outputRequestActual, outputRequestExpected);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(ChannelIDInput.ValidModels), MemberType = typeof(ChannelIDInput))]
        public async Task MediateInFlow_GenerateValidModelWithEmptyChannelID_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            var input = inputRequest.JsonDeserialize<InputRequestTest>();
            DispatcherMessage.BodyBytes = input.ToJson().ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("Content-Type", DispatcherMessage.RequestHeaders.Keys);
            var header = $"{DispatcherMessage.GetExtraValue<string>("TopupEbtekarToken")}";
            DispatcherMessage.RequestHeaders.TryGetValue("Authorization", out var actualAuth);
            DispatcherMessage.RequestHeaders.TryGetValue("Content-Type", out var contentType);
            Assert.Equal(header, actualAuth.First());
            Assert.Equal("application/json", contentType.First());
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
