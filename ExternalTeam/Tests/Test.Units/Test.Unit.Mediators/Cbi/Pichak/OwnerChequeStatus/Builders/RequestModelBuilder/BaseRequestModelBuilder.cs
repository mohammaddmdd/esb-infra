using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Pichak.OwnerChequeStatus.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.OwnerChequeStatus.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessfulModel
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

        private static InputRequest BuildValidModel()
        {
            return new InputRequest
            {
                IdCode = RandomGenerator.StringMaker.GetNumeric(10),
                IdType = RandomGenerator.IntegerMaker.Get(1, 5),
                SayadId = RandomGenerator.StringMaker.GetNumeric(10)
            };
        }
    }
}
