using Mediator.Sayah.TransferAccountOwner.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Sayah.TransferAccountOwner.Builders.RequestModelBuilder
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
                BankCode = RandomGenerator.StringMaker.Get(),
                FollowCode = RandomGenerator.StringMaker.Get(),
                OldNationalId = RandomGenerator.StringMaker.Get(),
                OldLegalId =  RandomGenerator.StringMaker.Get(),
                OldAccountOwnerType = "2",
                NewOwner = new NewOwner
                {
                    CustomerType = "1",
                    LegalId = RandomGenerator.StringMaker.Get(),
                    NationalCd = RandomGenerator.StringMaker.Get(),
                    Sex = "1",
                    ShahabCd = RandomGenerator.StringMaker.Get(),
                    SpecialCases = "1"
                }

            };
        }
    }
}
