using Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        #region Properties
        public static InputRequestTest ValidModel { get; }

        public static TheoryData<InputTest> SuccessfullyTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BaseRequestModelBuilder.ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        #endregion

        #region Constructor
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        #endregion

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                BankCode = RandomGenerator.StringMaker.Get(),
                FollowCode = RandomGenerator.StringMaker.Get(),
                ShebaId = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
