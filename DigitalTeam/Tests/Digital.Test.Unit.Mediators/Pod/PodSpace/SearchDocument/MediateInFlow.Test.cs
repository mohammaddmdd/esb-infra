using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Builders.RequestModelBuilder.Properties;
using Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.PodSpace.SearchDocument.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(ValidTestData.ContentType_Json.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal($"Bearer {BaseRequestModelBuilder.ValidModel.Token}", DispatcherMessage.RequestHeaders["Authorization"].Single());
            Assert.Equal(BaseRequestModelBuilder.ValidModel.BranchId.ToSafeString(), DispatcherMessage.RequestHeaders["Branch-Id"].Single());
            Assert.Equal(BaseRequestModelBuilder.ValidModel.FormType, DispatcherMessage.EndPointModel.QueryStrings["formType"]);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.BranchName, DispatcherMessage.EndPointModel.QueryStrings["branchName"]);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.FromDate.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["fromDate"]);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.ToDate.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["toDate"]);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.Size.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["size"]);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.Start.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["start"]);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.MetaQuery.ToSafeJson(), DispatcherMessage.SecondaryBodyBytes.ConvertToString());
        }

        [Fact]
        public async Task MediateInFlow_SuccessTokenLessRequest_Success()
        {
            var inputRequest = BaseRequestModelBuilder.BuildValidTokenLessModel();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(ValidTestData.ContentType_Json.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal($"Bearer {DispatcherMessage.ApiOptions[ConstVariables.Authorization]}", DispatcherMessage.RequestHeaders["Authorization"].Single());
            Assert.Equal(inputRequest.BranchId.ToSafeString(), DispatcherMessage.RequestHeaders["Branch-Id"].Single());
            Assert.Equal(inputRequest.FormType, DispatcherMessage.EndPointModel.QueryStrings["formType"]);
            Assert.Equal(inputRequest.BranchName, DispatcherMessage.EndPointModel.QueryStrings["branchName"]);
            Assert.Equal(inputRequest.FromDate.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["fromDate"]);
            Assert.Equal(inputRequest.ToDate.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["toDate"]);
            Assert.Equal(inputRequest.Size.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["size"]);
            Assert.Equal(inputRequest.Start.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["start"]);
            Assert.Equal(inputRequest.MetaQuery.ToSafeJson(), DispatcherMessage.SecondaryBodyBytes.ConvertToString());
        }

        [Theory]
        [MemberData(nameof(FormType.InvalidModel), MemberType = typeof(FormType))]
        public async Task MediateInFlow_GenerateInvalidFormType_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(MetaQuery.InvalidModel), MemberType = typeof(MetaQuery))]
        public async Task MediateInFlow_GenerateInvalidMetaQuery_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(Token.InvalidModel), MemberType = typeof(Token))]
        public async Task MediateInFlow_GenerateInvalidToken_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                SetApiOptions();
                DispatcherMessage.ApiOptions[ConstVariables.Authorization] = inputTest.RequestBody.JsonDeserialize<InputRequest>().Token;
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.NotNull(actual.ErrorList);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.MetaQueryValidModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidMetaQuery_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(inputTest.ExtraData.First().ToSafeString(), DispatcherMessage.SecondaryBodyBytes.ConvertToString());
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), inputTest.RsCode.First());
        }

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[ConstVariables.Authorization] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Dgt-PodSpaceSearchDocument-Size"] = RandomGenerator.IntegerMaker.Get().ToSafeString();
            DispatcherMessage.ApiOptions["Dgt-PodSpaceSearchDocument-Start"] = RandomGenerator.IntegerMaker.Get().ToSafeString();
        }
    }
}