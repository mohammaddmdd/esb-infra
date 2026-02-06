using Mediator.Ex.Pod.PodUploadFile.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Tilin.PodUploadFile.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessTokenLessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },BuildValidTokenLessModel().ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                File = RandomGenerator.StringMaker.GetBase64String(),
                FileName = RandomGenerator.StringMaker.Get(10),
                IsPublic = true,
                PostProcess = true,
                Unimportant = true,
                DelegationHash = RandomGenerator.StringMaker.Get(),
                ZoneNames = RandomGenerator.ListMaker.GetString(2),
                FolderHash = RandomGenerator.StringMaker.Get(),
                Path = RandomGenerator.StringMaker.Get(),
                UserMetadata = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                Tags = RandomGenerator.ListMaker.GetString(2),
                UploadKey = RandomGenerator.StringMaker.Get(),
                Token = RandomGenerator.StringMaker.Get()
            };
        }

        public static InputRequest BuildValidTokenLessModel()
        {
            var inputRequest = BuildValidModel();
            inputRequest.Token = string.Empty;
            return inputRequest;
        }
    }
}
