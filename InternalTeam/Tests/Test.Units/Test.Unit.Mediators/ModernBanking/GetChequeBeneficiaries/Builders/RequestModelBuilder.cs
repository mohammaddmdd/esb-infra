using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.GetChequeBeneficiaries.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetChequeBeneficiaries.Builders
{
    public static class RequestModelBuilder
    {
        
        public static TheoryData<InputTest> ValidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildValidModel().ToJson())
                };

                return theoryData;
            }

        }

        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt()},BuildInvalidModel().ToJson())
                };

                return theoryData;
            }
        }



        public static RequestModelTest BuildInvalidModel()
        {
            return new RequestModelTest() { NationalCode = RandomGenerator.StringMaker.Get(10) };
        }

        public static RequestModelTest BuildValidModel()
        {
            return new RequestModelTest() { NationalCode = RandomGenerator.StringMaker.GetNumeric(10) };
        }
    }
}