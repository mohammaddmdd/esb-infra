using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.ModernBanking.PayInstallmentMergedSepah.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.ModernBanking.PayInstallmentMergedSepah.Builders.RequestModelBuilder.Properties
{
    public class BankCode : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.BankCode);
                var theoryData = new TheoryData<InputTest>()
                {
                   InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>string.Empty)
                    }),new [] { propertyName }),
                     InputTest.Set(
                       new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                       DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                       {
                          DestructionSetting.Set(propertyName, c => null)
                       }),
                       new [] { propertyName }),

                   InputTest.Set(
                       new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                       DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                       {
                           DestructionSetting.Set(propertyName, c => RandomGenerator.DoubleMaker.Get())
                       }),
                       new [] { propertyName })
                 };

                return theoryData;
            }
        }
    }
}