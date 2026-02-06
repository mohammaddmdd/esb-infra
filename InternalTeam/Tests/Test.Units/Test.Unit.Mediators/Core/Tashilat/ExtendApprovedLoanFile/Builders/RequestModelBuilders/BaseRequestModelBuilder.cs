using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile.Models;
using Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile.Builders.RequestModelBuilders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                FileNumber = RandomGenerator.StringMaker.Get(),
                ExtendDuration = RandomGenerator.IntegerMaker.Get(),
                Location = RandomGenerator.StringMaker.Get(),
                PeriodAmount = RandomGenerator.ListMaker.GetString(1),
                PeriodInterest = RandomGenerator.ListMaker.GetString(1),
                PeriodDate = new List<string>() { RandomGenerator.StringMaker.GetPerisanDateTime(ConstVariables.PersianDateFormat), RandomGenerator.StringMaker.GetPerisanDateTime(ConstVariables.PersianDateFormat) }
            };
        }
    }
}
