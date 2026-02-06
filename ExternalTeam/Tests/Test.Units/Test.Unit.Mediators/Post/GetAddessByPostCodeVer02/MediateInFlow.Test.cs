using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models;
using Test.Unit.Shared.Models;
using Xunit;
using Newtonsoft.Json;
using Test.Unit.Shared.Resources;
using System.Linq;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Mediator.Post.GetAddessByPostCodeVer02.Models;

namespace Test.Unit.Mediators.Post.GetAddessByPostCodeVer02
{
    public class MediateInFlow : MediatorInitializer<Mediator.Post.GetAddessByPostCodeVer02.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.SetExtraValue("PostServiceToken", RandomGenerator.StringMaker.Get());
        }

        #region InvalidScenarios

        [Theory]
        [MemberData(nameof(ClientBatchIDTest.InvalidData), MemberType = typeof(ClientBatchIDTest))]
        public async Task MediateInFlow_GenerateInvalidClientBatchID_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(PostCodesTest.InvalidData), MemberType = typeof(PostCodesTest))]
        public async Task MediateInFlow_GenerateInvalidPostCodes_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        #endregion

        #region ValidScenarios

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest) => await AssertValidRequest(inputTest);

        [Theory, MemberData(nameof(ClientRowIDTest.ValidData), MemberType = typeof(ClientRowIDTest))]
        public async Task MediateInFlow_SuccessfulValidClientRowIDTestRequest_Successfull(InputTest inputTest) => await AssertValidRequest(inputTest);

        [Theory, MemberData(nameof(PostCodeTest.ValidData), MemberType = typeof(PostCodeTest))]
        public async Task MediateInFlow_SuccessfulValidPostCodeRequest_Successfull(InputTest inputTest) => await AssertValidRequest(inputTest);

        [Theory, MemberData(nameof(SignatureTest.ValidData), MemberType = typeof(SignatureTest))]
        public async Task MediateInFlow_SuccessfulValidSignatureRequest_Successfull(InputTest inputTest) => await AssertValidRequest(inputTest);

        #endregion

        #region PrivateMethods

        private async Task GenerateException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponseWithValue>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        private async Task AssertValidRequest(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "Authorization");
            Assert.Equal(DispatcherMessage.GetExtraValue<string>("PostServiceToken"), DispatcherMessage.RequestHeaders.GetValueOrDefault("Authorization").First());

            var expectedOutputRequest = OutputRequestTest.Set(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var actualOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);

            Assert.Empty(compareResult);
        }

        #endregion
    }

}
