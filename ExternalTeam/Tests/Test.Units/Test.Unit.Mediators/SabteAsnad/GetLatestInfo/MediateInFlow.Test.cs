using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Builders.RequestModelBuilder;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Shared.Helpers;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models;
using Mediator.Ex.SabtAsnad.GetLatestInfo.Models;
using System.Text;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Shared;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.SabtAsnad.GetLatestInfo.Mediator>
    {
        #region Constructors

        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        #endregion         

        [Theory]
        [MemberData(nameof(NationalCodeInputModels.InFlowValidData), MemberType = typeof(NationalCodeInputModels))]
        public async Task MediateInFlow_GenerateValidDataNationalCode_Success(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory]
        [MemberData(nameof(NameInputModels.InFlowValidData), MemberType = typeof(NameInputModels))]
        public async Task MediateInFlow_GenerateValidDataName_Success(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediatInFlow_ValidData_Success(InputTest inputTest) => await GenerateValidTest(inputTest);

        public async Task GenerateValidTest(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(SabtAsnadConsts.ContentType, DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);

            var auth = $"{DispatcherMessage.ApiOptions[SabtAsnadConsts.GsbUsername]}:{DispatcherMessage.ApiOptions[SabtAsnadConsts.GsbPassword]}";
            var authorization = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";
            Assert.Equal(authorization, DispatcherMessage.RequestHeaders[SabtAsnadConsts.Authorization].First());
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey(SabtAsnadConsts.Authorization));
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var expected = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>(), DispatcherMessage.ApiOptions[SabtAsnadConsts.ServiceUsername], DispatcherMessage.ApiOptions[SabtAsnadConsts.ServicePassword]);

            var response = ObjectComparer.Compare(actual, expected);
            Assert.True(response.Count == 0);
        }

        [Theory]
        [MemberData(nameof(NationalCodeNameInputModels.InFlowInvalidData), MemberType = typeof(NationalCodeNameInputModels))]
        public async Task MediatInFlow_NullOrEmptyNameAndNationalCode_UnSuccess(InputTest inputTest)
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

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions[SabtAsnadConsts.GsbUsername] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[SabtAsnadConsts.GsbPassword] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[SabtAsnadConsts.ServiceUsername] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[SabtAsnadConsts.ServicePassword] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.StaticValues[SabtAsnadConsts.SabteAsnadGsbEnable] = "true";
        }

        #endregion
    }
}
