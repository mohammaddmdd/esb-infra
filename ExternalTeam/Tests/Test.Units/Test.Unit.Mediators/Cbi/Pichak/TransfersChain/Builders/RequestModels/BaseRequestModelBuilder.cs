using Mediator.Pichak.TransfersChain.Models;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.TransfersChain.Builders.RequestModels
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

        private static InputRequest BuildValidModel()
        {
            return new InputRequest
            {
                ChequeType= RandomGenerator.IntegerMaker.Get(1, 9),
                IdCode = RandomGenerator.StringMaker.GetNumeric(10),
                IdType = RandomGenerator.IntegerMaker.Get(1, 5),
                SayadId= RandomGenerator.StringMaker.GetNumeric(10)
            };
        }
    }
}
