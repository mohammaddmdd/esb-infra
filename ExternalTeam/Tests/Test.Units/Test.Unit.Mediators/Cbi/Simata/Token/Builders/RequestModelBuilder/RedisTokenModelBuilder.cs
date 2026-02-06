using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Simata.Token.Builders.RequestModelBuilder;
using Mediator.Ex.Safteh.Token.Models;

namespace Test.Unit.Mediators.Cbi.Simata.Token.Builders.RequestModelBuilder
{
    public class RedisTokenModelBuilder
    {
        public static RedisData ValidModel { get; }
        static RedisTokenModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static RedisData BuildValidModel()
        {
            return new RedisData()
            {
                Token = RandomGenerator.StringMaker.Get(10),
                Dto = "2022-02-07 05:13:20" 
            };
        }
    }
}
