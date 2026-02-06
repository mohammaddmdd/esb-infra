using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Hoda.GetData.Models;

namespace Test.Unit.Mediators.Hoda.GetData.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static Response ValidSuccessModel { get; }
        public static Response ValidFailedModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidSuccessModel = BuildSuccessModel();
            ValidFailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidSuccessModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.NotFound.ToSafeInt() },ValidFailedModel.ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                Status = "OK",
                PayLoad = new PayLoad()
                {
                    Alive = 1,
                    Birthdate = 13600115,
                    City = "اراک",
                    Family = "حسن پور",
                    FatherName = "رضا",
                    Gender = 1,
                    IdentityAssertion = "qwertyuiasdfghjklzxcvbnmwerfghnjwsdcfvasxcvyhnhjmn52hngfgsf546nsxbvgdshfg8676thbg2346eyrhdf234erytfg23wretfgh567yujh",
                    Mobile = "09123456789",
                    Name = "حسن",
                    Nin = 75679515,

                }
            };
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                Status = "NOT_FOUND",
                Error = "Not founds any transaction with received refId!"
            };
        }
    }

}
