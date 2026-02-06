using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.GetChequeBeneficiaries.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetChequeBeneficiaries.Builders
{
    public class ResponseSuccessModel
    {
        public static TheoryData<InputTest> ValidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildValidModel().ToJson(), 
                    new []{nameof(RequestModelTest.NationalCode)})
                };

                return theoryData;
            }

        }

        public static ResponseModelTest BuildValidModel()
        {
            return new ResponseModelTest()
            {
                ChequeBeneficiaries = new List<Chequebeneficiary>()
                {
                  new Chequebeneficiary()
                   {
                    NationalCode = RandomGenerator.StringMaker.Get(),
                    CustomerType = RandomGenerator.StringMaker.Get(),
                    Name= RandomGenerator.StringMaker.Get(),
                    LastName =RandomGenerator.StringMaker.Get()
                   }
                }
            };
        }
    }
}
