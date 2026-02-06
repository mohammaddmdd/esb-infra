using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.Models;

namespace Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }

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

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest()
            {
                SayadId = RandomGenerator.StringMaker.Get(2),
                RevokeDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                Owner = RandomGenerator.StringMaker.Get(),
                Holder = RandomGenerator.StringMaker.Get(),
                CertificateProfileTypeId = RandomGenerator.StringMaker.Get(),
                ChequeMedia = RandomGenerator.IntegerMaker.Get(),
            };
        }
    }
}
