using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Cheque.TransferSayadCheque.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.TransferSayadCheque.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModel ValidModel { get; }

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
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestModel BuildValidModel()
        {
            return new InputRequestModel
            {
                SayadId = RandomGenerator.StringMaker.Get(),
                ChequeNumber = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.StringMaker.GetNumeric(2),
                ChequeDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                ChequeType = RandomGenerator.StringMaker.Get(),
                ChequeMedia = RandomGenerator.StringMaker.Get(),
                AcquireIban = RandomGenerator.StringMaker.GetNumeric(10),
                CarrierNationalCode = RandomGenerator.StringMaker.GetNumeric(2),
                CarrierNationality = RandomGenerator.StringMaker.Get(),
                RearImage = RandomGenerator.StringMaker.Get(),
                FrontImage = RandomGenerator.StringMaker.Get(),
                Acquires = new List<Acquire> { new Acquire { RealCustomer = RandomGenerator.BoolMaker.Get(), NationalityCode = RandomGenerator.StringMaker.Get(), NationalCode = RandomGenerator.StringMaker.GetNumeric(2) } },

            };
        }
    }
}
