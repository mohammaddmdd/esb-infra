using Newtonsoft.Json;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Pichak.CancelCheque.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Pichak.CancelCheque.Builders.RequestModelBuilder;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Shared.Generators;
using Mediator.Pichak.CancelCheque.Models;
using FluentAssertions;

namespace Test.Unit.Mediators.Cbi.Pichak.CancelCheque
{
    public class MediateInFlow : MediatorInitializer<Mediator.Pichak.CancelCheque.Mediator>
    {

        #region InvalidMethods
        [Theory]
        [MemberData(nameof(CancelDateProperty.InvalidTheory), MemberType = typeof(CancelDateProperty))]
        public async Task MediateInFlow_GenerateInvalidCancelDate_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(CancelDescriptionProperty.InvalidTheory), MemberType = typeof(CancelDescriptionProperty))]
        public async Task MediateInFlow_GenerateInvalidCancelDescription_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(IdCodeProperty.InvalidTheory), MemberType = typeof(IdCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidCancelerIdCode_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(IdTypeProperty.InvalidTheory), MemberType = typeof(IdTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidCancelerIdType_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(ShahabIdProperty.InvalidTheory), MemberType = typeof(ShahabIdProperty))]
        public async Task MediateInFlow_GenerateInvalidCancelerShahabIdProperty_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(SayadIdProperty.InvalidTheory), MemberType = typeof(SayadIdProperty))]
        public async Task MediateInFlow_GenerateInvalidSayadIdProperty_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfullyTheory), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
            {
                inputRequest = inputTest.RequestBody;
            }

            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", RandomGenerator.StringMaker.Get(10));
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var input = JsonConvert.DeserializeObject<InputRequest>(inputRequest);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();

            var expected = OutputRequestModelBuilder.Create(input);
            actual.Should().BeEquivalentTo(expected);

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("x-jws-signature"));
        }

        #region PrivateMethods
        private async Task ExecuteInvalid(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));

                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                Assert.Contains(actual.ErrorList, e => e.ParamPath == errorPath);
            }
        }
        #endregion

    }
}
