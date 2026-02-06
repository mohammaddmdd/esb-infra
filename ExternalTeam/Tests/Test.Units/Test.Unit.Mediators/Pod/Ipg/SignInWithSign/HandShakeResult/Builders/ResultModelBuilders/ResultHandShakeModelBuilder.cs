using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeResult.Builders.ResultModelBuilders.ResultHandShakeModels;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeResult.Builders.ResultModelBuilders
{
    internal static class ResultHandShakeModelBuilder
    {
        private static ResultDataHandShake ResultDataHandShake { get; }

        public static ResultHandShake ValidResultHandShake { get; }

        static ResultHandShakeModelBuilder()
        {
            ResultDataHandShake = BuildResultDataHandShake();
            ValidResultHandShake = BuildResultHandShake(ResultDataHandShake);
        }

        public static TheoryData<InputTest> UnSuccessResultHandShake
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildUnSuccessResultHandShake().ToJson()),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> InvalidResultHandShake
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, null),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, string.Empty),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, " ")
                };

                return theoryData;
            }
        }

        private static ResultHandShake BuildResultHandShake(ResultDataHandShake data)
        {
            return new ResultHandShake
            {
                IsSuccess = true,
                RsCode = RsCodeResource.SuccessResult.ToSafeInt(),
                ResultData = data
            };
        }

        private static ResultHandShake BuildUnSuccessResultHandShake()
        {
            return new ResultHandShake
            {
                IsSuccess = false,
                RsCode = RsCodeResource.UnknownError.ToSafeInt(),
                ResultData = null
            };
        }

        private static ResultDataHandShake BuildResultDataHandShake()
        {
            return new ResultDataHandShake
            {
                KeyId = RandomGenerator.StringMaker.Get(10)
            };
        }
    }
}