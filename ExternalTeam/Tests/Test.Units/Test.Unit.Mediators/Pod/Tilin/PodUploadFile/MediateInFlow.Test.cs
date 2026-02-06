using Mediator.Ex.Pod.PodUploadFile.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Tilin.PodUploadFile.Builders.RequestModelBuilder;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Tilin.PodUploadFile
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Pod.PodUploadFile.Mediator>
    {
        [Theory]
        [MemberData(nameof(File.InvalidModel), MemberType = typeof(File))]
        public async Task MediateInFlow_GenerateInvalidFile_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(FileName.InvalidModel), MemberType = typeof(FileName))]
        public async Task MediateInFlow_GenerateInvalidFileName_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions["PodTinyLinkToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodTinyLinkToken"];
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.MultipartContents);
            Assert.Contains($"isPublic=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"postProcess=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"unimportant=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"folderHash=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"path=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"userMetadata=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"description=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"uploadKey=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"tags=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"zoneNames=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"delegationHash=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Equal($"Bearer {BaseRequestModelBuilder.ValidModel.Token}", DispatcherMessage.RequestHeaders["Authorization"][0]);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessTokenLessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessTokenLessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions["PodTinyLinkToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodTinyLinkToken"];
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.MultipartContents);
            Assert.Contains($"isPublic=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"postProcess=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"unimportant=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"folderHash=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"path=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"userMetadata=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"description=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"uploadKey=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"tags=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"zoneNames=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Contains($"delegationHash=", DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Equal($"Bearer {DispatcherMessage.ApiOptions["PodTinyLinkToken"]}", DispatcherMessage.RequestHeaders["Authorization"][0]);
        }

        [Theory]
        [MemberData(nameof(Token.InvalidModel), MemberType = typeof(Token))]
        public async Task MediateInFlow_GenerateInvalidToken_ThrowsException(InputTest inputTest)
        {
            try
            {
                var inputRequest = BaseRequestModelBuilder.ValidModel;
                inputRequest.Token = inputTest.RequestBody;
                DispatcherMessage.ApiOptions["PodTinyLinkToken"] = inputTest.RequestBody.JsonDeserialize<InputRequest>().Token;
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
    }
}
