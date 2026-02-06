using Mediator.Pichak.CancelCheque.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.CancelCheque.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        #region Properties
        public static InputRequest ValidModel { get; }
        #endregion

        #region Constructor
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        #endregion

        public static TheoryData<InputTest> SuccessfullyTheory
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

        private static InputRequest BuildValidModel()
        {
            return new InputRequest
            {
                SayadId = RandomGenerator.StringMaker.Get(16),
                CancelDescription = RandomGenerator.StringMaker.Get(250),
                CancelDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                Canceller = new PureCanceller
                {
                    IdCode = RandomGenerator.StringMaker.Get(),
                    IdType = RandomGenerator.IntegerMaker.Get(),
                    ShahabId = RandomGenerator.StringMaker.Get(16),
                },
                CancellerAgent = new PureCancellerAgent
                {
                    IdCode = RandomGenerator.StringMaker.Get(),
                    IdType = RandomGenerator.IntegerMaker.Get(),
                    ShahabId = RandomGenerator.StringMaker.Get(16),
                }
            };
        }
    }
}
