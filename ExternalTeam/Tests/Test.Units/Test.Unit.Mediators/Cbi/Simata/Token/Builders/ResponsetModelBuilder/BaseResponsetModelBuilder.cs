using Xunit;
using System;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Safteh.Token.Models;

namespace Test.Unit.Mediators.Cbi.Simata.Token.Builders.ResponsetModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessfulModel();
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

        private static Response BuildSuccessfulModel()
        {
            return new Response()
            {
                ResCode = 1,
                ResMessage = RandomGenerator.StringMaker.Get(),
                Info = new InfoResult
                {
                    Token = RandomGenerator.StringMaker.Get(),
                    Ttl = 24,
                    Dto = RandomGenerator.StringMaker.Get(),
                },
            };
        }
    }
}
