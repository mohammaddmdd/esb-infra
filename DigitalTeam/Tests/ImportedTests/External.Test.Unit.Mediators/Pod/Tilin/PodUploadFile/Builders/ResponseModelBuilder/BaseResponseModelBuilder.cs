using Mediator.Ex.Pod.PodUploadFile.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Tilin.PodUploadFile.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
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

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                Status = 200,
                Error = null,
                Message = null,
                Timestamp = RandomGenerator.StringMaker.GetDateTimeNow("o"),
                Path = RandomGenerator.StringMaker.Get(),
                Reference = RandomGenerator.StringMaker.GetGuid(),
                Result = new ResponseData
                {
                    Attributes = RandomGenerator.ListMaker.GetString(5),
                    Created = RandomGenerator.LongMaker.GetUniversalDateTime(),
                    Extension = RandomGenerator.StringMaker.Get(),
                    Hash = RandomGenerator.StringMaker.Get(),
                    Name = RandomGenerator.StringMaker.Get(),
                    ParentHash = RandomGenerator.StringMaker.Get(),
                    Size = RandomGenerator.LongMaker.Get(),
                    Updated = RandomGenerator.LongMaker.GetUniversalDateTime(),
                    Thumbnail = RandomGenerator.StringMaker.Get(),
                    Type = RandomGenerator.StringMaker.Get(),
                    Version = RandomGenerator.LongMaker.Get(),
                    Owner = new OwnerResponse
                    {
                        Avatar = RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        Roles = RandomGenerator.ListMaker.GetString(2),
                        SsoId = RandomGenerator.LongMaker.Get(),
                        Username = RandomGenerator.StringMaker.Get()
                    },
                    Uploader = new UploaderResponse
                    {
                        Avatar = RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        Roles = RandomGenerator.ListMaker.GetString(2),
                        SsoId = RandomGenerator.LongMaker.Get(),
                        Username = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }
    }
}
