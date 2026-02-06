using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cms.GetOrganizationBonCards.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.GetOrganizationBonCards.Builders
{
    public class BaseRequestModelBuilder
    {

        public static InputRequestModelTest ValidModel { get; }


        static BaseRequestModelBuilder() => ValidModel = BuildValidModel();


        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                return new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };
            }
        }

        public static TheoryData<InputTest> FailureModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                   InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set( nameof(InputRequestModelTest.IssueDateFrom), c=>RandomGenerator.StringMaker.Get(10))
                    }),new [] {nameof(InputRequestModelTest.IssueDateFrom)  }),
                   InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set( nameof(InputRequestModelTest.IssueDateTo), c=>RandomGenerator.StringMaker.Get(10))
                    }),new [] {nameof(InputRequestModelTest.IssueDateTo)  }),
                 };

                return theoryData;

            }
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {

                CardNumber = RandomGenerator.StringMaker.Get(16),
                CardState = RandomGenerator.IntegerMaker.Get(),
                CustomerNumber = RandomGenerator.StringMaker.Get(),
                FirstResult = RandomGenerator.IntegerMaker.Get(),
                IssueDateFrom = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                IssueDateTo = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                MaxResult = RandomGenerator.IntegerMaker.Get(),
                OrganizationId = RandomGenerator.LongMaker.Get()
            };
        }

      
    }
}
